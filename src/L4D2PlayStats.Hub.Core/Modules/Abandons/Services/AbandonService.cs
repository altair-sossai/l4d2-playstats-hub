using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Models;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Services;

public class AbandonService(
    HubDbContext dbContext,
    HubState hubState,
    IClock clock,
    ISettingsService settingsService,
    IPenaltyService penaltyService,
    IBanService banService) : IAbandonService
{
    public Task<Page<Abandon>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default)
    {
        var profiles = dbContext.PlayerProfiles;
        var abandons = dbContext.Abandons.AsNoTracking().Include(abandon => abandon.GameServer);

        return search
            .Apply(
                abandons,
                abandon => abandon.CommunityId,
                abandon => profiles.Where(profile => profile.CommunityId == abandon.CommunityId).Select(profile => profile.DisplayName ?? profile.Name).FirstOrDefault(),
                abandon => abandon.Name)
            .OrderByDescending(abandon => abandon.LeftAtUtc)
            .ThenByDescending(abandon => abandon.Id)
            .ToPageAsync(page, size, cancellationToken);
    }

    public async Task<AbandonReportResult> ReportAsync(GameServer server, AbandonReport report, CancellationToken cancellationToken = default)
    {
        await using (await hubState.GateAsync($"abandon_{report.CommunityId}", cancellationToken))
        {
            var now = clock.UtcNow;
            var secondsAgo = Math.Clamp(report.SecondsAgo, 0, AppConsts.PenaltyLongestReportDelayInSeconds);
            var leftAt = now.AddSeconds(-secondsAgo);

            if (await RepeatedAsync(report.CommunityId, leftAt, cancellationToken) is { } repeated)
                return new AbandonReportResult(PenaltyOutcome.Repeated, repeated);

            // Whoever is banned cannot come back, whatever the reason they left for.
            if (await banService.IsBannedAsync(report.CommunityId, BanScopes.Servers, cancellationToken))
                return new AbandonReportResult(PenaltyOutcome.Excused);

            var settings = await settingsService.GetAsync<AbandonSettings>(cancellationToken);
            var status = settings.Mode == PenaltyMode.Apply ? PenaltyStatus.Applied : PenaltyStatus.Recorded;
            var penalty = settings.Penalty(await StepAsync(report.CommunityId, status, leftAt, settings.DaysToForget, cancellationToken));

            var abandon = new Abandon
            {
                CommunityId = report.CommunityId,
                Name = Text.Clip(report.Name, AppConsts.LivePlayerNameMaxLength),
                GameServerId = server.Id,
                Map = Text.Clip(report.Map, AppConsts.MapNameMaxLength),
                Kind = report.Kind,
                Status = status,
                LeftAtUtc = leftAt,
                CreatedAtUtc = now,
                Step = penalty.Step,
                Points = penalty.Points,
                BanInHours = penalty.BanInHours
            };

            dbContext.Abandons.Add(abandon);
            await dbContext.SaveChangesAsync(cancellationToken);

            if (status == PenaltyStatus.Recorded)
                return new AbandonReportResult(PenaltyOutcome.Recorded, abandon);

            // The game server may give up waiting, and the abandon is already recorded as punished.
            await PunishAsync(abandon, report.Reason, CancellationToken.None);

            return new AbandonReportResult(PenaltyOutcome.Applied, abandon);
        }
    }

    public async Task<bool> RevokeAsync(int abandonId, string? reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        var abandon = await dbContext.Abandons.FirstOrDefaultAsync(item => item.Id == abandonId && item.Status != PenaltyStatus.Revoked, cancellationToken);

        if (abandon == null)
            return false;

        // Marked as undone only at the end: what fails halfway can be undone again.
        await penaltyService.RevokeAsync(SourceOf(abandon), reason, actor, cancellationToken);

        abandon.Status = PenaltyStatus.Revoked;
        abandon.RevokedByCommunityId = actor.CommunityId;
        abandon.RevokedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength);
        abandon.RevokedAtUtc = clock.UtcNow;
        abandon.RevocationReason = Text.Clip(reason, AppConsts.PenaltyRevocationReasonMaxLength);

        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    // The game server sends an abandon again when it does not hear the answer of the site.
    private Task<Abandon?> RepeatedAsync(long communityId, DateTime leftAt, CancellationToken cancellationToken)
    {
        var from = leftAt.AddMinutes(-AppConsts.AbandonRepeatedWindowInMinutes);
        var to = leftAt.AddMinutes(AppConsts.AbandonRepeatedWindowInMinutes);

        return dbContext.Abandons.AsNoTracking().FirstOrDefaultAsync(abandon => abandon.CommunityId == communityId && abandon.LeftAtUtc >= from && abandon.LeftAtUtc <= to, cancellationToken);
    }

    private async Task<int> StepAsync(long communityId, PenaltyStatus status, DateTime leftAt, int daysToForget, CancellationToken cancellationToken)
    {
        var earlier = await dbContext.Abandons
            .AsNoTracking()
            .Where(abandon => abandon.CommunityId == communityId && abandon.Status == status && abandon.LeftAtUtc < leftAt)
            .OrderByDescending(abandon => abandon.LeftAtUtc)
            .Select(abandon => abandon.LeftAtUtc)
            .Take(AppConsts.PenaltyLastStep)
            .ToListAsync(cancellationToken);

        return PenaltyLadder.Step(leftAt, earlier, daysToForget);
    }

    private Task PunishAsync(Abandon abandon, string reason, CancellationToken cancellationToken)
    {
        var order = new PenaltyOrder
        {
            CommunityId = abandon.CommunityId,
            Name = abandon.Name,
            Points = abandon.Points,
            BanInHours = abandon.BanInHours,
            Reason = reason,
            AppliesAtUtc = abandon.LeftAtUtc,
            Source = SourceOf(abandon)
        };

        return penaltyService.ApplyAsync(order, new BanActor(null, null), cancellationToken);
    }

    private static PenaltySource SourceOf(Abandon abandon)
    {
        return new PenaltySource
        {
            AbandonId = abandon.Id
        };
    }
}
