using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Models;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Services;

public class IncidentService(
    HubDbContext dbContext,
    HubState hubState,
    IClock clock,
    ISettingsService settingsService,
    IPenaltyService penaltyService,
    IClipService clipService) : IIncidentService
{
    public Task<Page<Incident>> TeamDamagePageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestAsync(dbContext.Incidents.Where(incident => incident.Kind == IncidentKind.TeamDamage), search, page, size, cancellationToken);
    }

    public Task<Page<Incident>> DeathsPageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestAsync(dbContext.Incidents.Where(incident => incident.Kind != IncidentKind.TeamDamage), search, page, size, cancellationToken);
    }

    public Task<Incident?> FindAsync(int incidentId, CancellationToken cancellationToken = default)
    {
        return dbContext.Incidents
            .AsNoTracking()
            .Include(incident => incident.GameServer)
            .FirstOrDefaultAsync(incident => incident.Id == incidentId, cancellationToken);
    }

    public async Task<IncidentReportResult> ReportAsync(GameServer server, IncidentReport report, CancellationToken cancellationToken = default)
    {
        await using (await GateAsync(report.CommunityId, cancellationToken))
        {
            var now = clock.UtcNow;
            var secondsAgo = Math.Clamp(report.SecondsAgo, 0, AppConsts.PenaltyLongestReportDelayInSeconds);
            var happenedAt = now.AddSeconds(-secondsAgo);

            if (await RepeatedAsync(report, happenedAt, cancellationToken) is { } repeated)
                return new IncidentReportResult(PenaltyOutcome.Repeated, repeated);

            var settings = await settingsService.GetAsync<IncidentSettings>(cancellationToken);
            var applies = report.Kind == IncidentKind.TeamDamage && settings.TeamDamageMode == PenaltyMode.Apply;

            var incident = new Incident
            {
                CommunityId = report.CommunityId,
                Name = Text.Clip(report.Name, AppConsts.LivePlayerNameMaxLength),
                GameServerId = server.Id,
                Map = Text.Clip(report.Map, AppConsts.MapNameMaxLength),
                Kind = report.Kind,
                Status = applies ? PenaltyStatus.Applied : PenaltyStatus.Recorded,
                HappenedAtUtc = happenedAt,
                CreatedAtUtc = now,
                Details = JsonSerializer.Serialize(report.Details)
            };

            if (applies)
                await ChargeAsync(incident, settings, cancellationToken);

            dbContext.Incidents.Add(incident);
            await dbContext.SaveChangesAsync(cancellationToken);

            // The game server may give up waiting, and the incident is already recorded as punished.
            if (applies)
                await penaltyService.ApplyAsync(OrderOf(incident, report.Reason), new BanActor(null, null), CancellationToken.None);

            await KeepClipAsync(server, incident, settings, CancellationToken.None);

            return new IncidentReportResult(applies ? PenaltyOutcome.Applied : PenaltyOutcome.Recorded, incident);
        }
    }

    public async Task<bool> PunishAsync(int incidentId, string reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        var communityId = await dbContext.Incidents.Where(item => item.Id == incidentId).Select(item => item.CommunityId).FirstOrDefaultAsync(cancellationToken);

        await using (await GateAsync(communityId, cancellationToken))
        {
            var incident = await dbContext.Incidents.FirstOrDefaultAsync(item => item.Id == incidentId && item.Status == PenaltyStatus.Recorded, cancellationToken);

            if (incident == null)
                return false;

            var settings = await settingsService.GetAsync<IncidentSettings>(cancellationToken);

            incident.Status = PenaltyStatus.Applied;
            await ChargeAsync(incident, settings, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            await penaltyService.ApplyAsync(OrderOf(incident, reason), actor, CancellationToken.None);

            return true;
        }
    }

    public async Task<bool> RevokeAsync(int incidentId, string? reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        var incident = await dbContext.Incidents.FirstOrDefaultAsync(item => item.Id == incidentId && item.Status != PenaltyStatus.Revoked, cancellationToken);

        if (incident == null)
            return false;

        // Marked as undone only at the end: what fails halfway can be undone again.
        await penaltyService.RevokeAsync(SourceOf(incident), reason, actor, cancellationToken);

        incident.Status = PenaltyStatus.Revoked;
        incident.RevokedByCommunityId = actor.CommunityId;
        incident.RevokedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength);
        incident.RevokedAtUtc = clock.UtcNow;
        incident.RevocationReason = Text.Clip(reason, AppConsts.PenaltyRevocationReasonMaxLength);

        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private Task<SemaphoreRelease> GateAsync(long communityId, CancellationToken cancellationToken)
    {
        return hubState.GateAsync($"incident_{communityId}", cancellationToken);
    }

    // The game server sends an incident again when it does not hear the answer of the site.
    private Task<Incident?> RepeatedAsync(IncidentReport report, DateTime happenedAt, CancellationToken cancellationToken)
    {
        var from = happenedAt.AddSeconds(-AppConsts.IncidentRepeatedWindowInSeconds);
        var to = happenedAt.AddSeconds(AppConsts.IncidentRepeatedWindowInSeconds);

        return dbContext.Incidents
            .AsNoTracking()
            .FirstOrDefaultAsync(incident => incident.CommunityId == report.CommunityId && incident.Kind == report.Kind && incident.HappenedAtUtc >= from && incident.HappenedAtUtc <= to, cancellationToken);
    }

    // Each kind has its own count: hurting the team does not make a first death cost more.
    private async Task ChargeAsync(Incident incident, IncidentSettings settings, CancellationToken cancellationToken)
    {
        var earlier = await dbContext.Incidents
            .AsNoTracking()
            .Where(item => item.CommunityId == incident.CommunityId && item.Kind == incident.Kind && item.Status == PenaltyStatus.Applied && item.HappenedAtUtc < incident.HappenedAtUtc)
            .OrderByDescending(item => item.HappenedAtUtc)
            .Select(item => item.HappenedAtUtc)
            .Take(AppConsts.PenaltyLastStep)
            .ToListAsync(cancellationToken);

        var penalty = settings.Penalty(PenaltyLadder.Step(incident.HappenedAtUtc, earlier, settings.DaysToForget));

        incident.Step = penalty.Step;
        incident.Points = penalty.Points;
        incident.BanInHours = penalty.BanInHours;
    }

    private async Task KeepClipAsync(GameServer server, Incident incident, IncidentSettings settings, CancellationToken cancellationToken)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        if (!settings.Clips || !modules.IsEnabled(HubModule.Clips))
            return;

        var command = new ClipCommand
        {
            CommunityId = incident.CommunityId,
            Name = incident.Name,
            Team = LiveTeam.Survivor
        };

        var clip = await clipService.RecordAsync(server, command, incident.HappenedAtUtc, cancellationToken);

        if (clip == null)
            return;

        incident.ClipId = clip.Id;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private Task<Page<Incident>> NewestAsync(IQueryable<Incident> incidents, PlayerSearch search, int page, int size, CancellationToken cancellationToken)
    {
        var profiles = dbContext.PlayerProfiles;

        return search
            .Apply(
                incidents.AsNoTracking().Include(incident => incident.GameServer),
                incident => incident.CommunityId,
                incident => profiles.Where(profile => profile.CommunityId == incident.CommunityId).Select(profile => profile.DisplayName ?? profile.Name).FirstOrDefault(),
                incident => incident.Name)
            .OrderByDescending(incident => incident.HappenedAtUtc)
            .ThenByDescending(incident => incident.Id)
            .ToPageAsync(page, size, cancellationToken);
    }

    private static PenaltyOrder OrderOf(Incident incident, string reason)
    {
        return new PenaltyOrder
        {
            CommunityId = incident.CommunityId,
            Name = incident.Name,
            Points = incident.Points,
            BanInHours = incident.BanInHours,
            Reason = reason,
            AppliesAtUtc = incident.HappenedAtUtc,
            Source = SourceOf(incident)
        };
    }

    private static PenaltySource SourceOf(Incident incident)
    {
        return new PenaltySource
        {
            IncidentId = incident.Id
        };
    }
}
