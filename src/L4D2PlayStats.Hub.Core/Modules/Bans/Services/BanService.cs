using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Models;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Services;

public class BanService(
    HubDbContext dbContext,
    IClock clock,
    ISiteClock siteClock,
    IPlayerNameService playerNameService,
    IBanAlertService alertService,
    IRemoteCommandService remoteCommandService,
    INotificationService notifications) : IBanService
{
    public Task<Ban?> FindAsync(int banId, CancellationToken cancellationToken = default)
    {
        return dbContext.Set<Ban>().AsNoTracking().FirstOrDefaultAsync(ban => ban.Id == banId, cancellationToken);
    }

    public Task<Ban?> ActiveAsync(long communityId, BanScopes scopes, CancellationToken cancellationToken = default)
    {
        return Active().AsNoTracking().From(scopes).Where(ban => ban.CommunityId == communityId).OrderBy(ban => ban.CreatedAtUtc).FirstOrDefaultAsync(cancellationToken);
    }

    public Task<List<Ban>> ActiveListAsync(long communityId, CancellationToken cancellationToken = default)
    {
        return Active().AsNoTracking().Where(ban => ban.CommunityId == communityId).OrderBy(ban => ban.CreatedAtUtc).ThenBy(ban => ban.Id).ToListAsync(cancellationToken);
    }

    public Task<bool> IsBannedAsync(long communityId, BanScopes scope, CancellationToken cancellationToken = default)
    {
        return Active().From(scope).AnyAsync(ban => ban.CommunityId == communityId, cancellationToken);
    }

    public async Task<HashSet<long>> BannedAsync(IReadOnlyCollection<long> communityIds, BanScopes scopes, CancellationToken cancellationToken = default)
    {
        List<long> ids = [.. communityIds.Distinct()];

        if (ids.Count == 0)
            return [];

        var banned = await Active().AsNoTracking().From(scopes).Where(ban => ids.Contains(ban.CommunityId)).Select(ban => ban.CommunityId).ToListAsync(cancellationToken);

        return [.. banned];
    }

    public Task<Page<Ban>> PageAsync(BanListQuery query, int page, int size, CancellationToken cancellationToken = default)
    {
        return query.Search
            .Apply(Filtered(query), ban => ban.CommunityId, ban => ban.Name, ban => ban.Reason)
            .OrderByDescending(ban => ban.CreatedAtUtc)
            .ThenByDescending(ban => ban.Id)
            .ToPageAsync(page, size, cancellationToken);
    }

    public Task<int> CountAsync(BanListQuery query, CancellationToken cancellationToken = default)
    {
        return Filtered(query).CountAsync(cancellationToken);
    }

    public Task<List<Ban>> HistoryAsync(long communityId, CancellationToken cancellationToken = default)
    {
        return dbContext.Set<Ban>()
            .AsNoTracking()
            .Where(ban => ban.CommunityId == communityId)
            .OrderByDescending(ban => ban.CreatedAtUtc)
            .ThenByDescending(ban => ban.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<BanSaveResult> AddAsync(BanRequest request, BanActor actor, CancellationToken cancellationToken = default)
    {
        if (!SteamIds.IsValid(request.CommunityId))
            return BanSaveResult.InvalidPlayer;

        var now = clock.UtcNow;

        if (request.EndsAtUtc <= now)
            return BanSaveResult.InvalidEnd;

        if (request.Scopes == BanScopes.None)
            return BanSaveResult.InvalidScopes;

        var blocked = request.Scopes & await BlockedAsync(request.CommunityId, null, cancellationToken);
        var scopes = request.Scopes & ~blocked;

        if (scopes == BanScopes.None || (blocked != BanScopes.None && !request.OnlyMissingScopes))
            return BanSaveResult.AlreadyBanned;

        var ban = new Ban
        {
            CommunityId = request.CommunityId,
            Name = Text.Clip(request.Name, AppConsts.LivePlayerNameMaxLength) ?? Text.Clip(await playerNameService.RealNameAsync(request.CommunityId, cancellationToken), AppConsts.LivePlayerNameMaxLength),
            Reason = Text.Clip(request.Reason, AppConsts.BanReasonMaxLength),
            Scopes = scopes,
            Source = BanSource.Site,
            RelatedToBanId = request.RelatedToBanId,
            ReportId = request.ReportId,
            AbandonId = request.AbandonId,
            IncidentId = request.IncidentId,
            CreatedByCommunityId = actor.CommunityId,
            CreatedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength),
            CreatedAtUtc = now,
            EndsAtUtc = request.EndsAtUtc
        };

        dbContext.Set<Ban>().Add(ban);
        Notify(ban.CommunityId, BanNotices.Banned(scopes));
        await dbContext.SaveChangesAsync(cancellationToken);

        if (scopes.HasFlag(BanScopes.Servers))
            await alertService.ResolveAsync(ban.CommunityId, actor.CommunityId, cancellationToken);

        await SyncAsync(ban.CommunityId, scopes, actor, cancellationToken);

        return BanSaveResult.Saved;
    }

    public async Task<BanSaveResult> EditAsync(int banId, BanScopes scopes, DateTime? endsAtUtc, string? reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        var now = clock.UtcNow;
        var ban = await Active().FirstOrDefaultAsync(item => item.Id == banId, cancellationToken);

        if (ban == null)
            return BanSaveResult.NotFound;

        if (endsAtUtc <= now)
            return BanSaveResult.InvalidEnd;

        if (scopes == BanScopes.None)
            return BanSaveResult.InvalidScopes;

        if ((scopes & await BlockedAsync(ban.CommunityId, ban.Id, cancellationToken)) != BanScopes.None)
            return BanSaveResult.AlreadyBanned;

        var before = ban.Scopes;

        ban.Scopes = scopes;
        ban.EndsAtUtc = endsAtUtc;
        ban.Reason = Text.Clip(reason, AppConsts.BanReasonMaxLength);
        Updated(ban, actor);
        Notify(ban.CommunityId, BanNotices.Banned(scopes & ~before));
        Notify(ban.CommunityId, BanNotices.Lifted(before & ~scopes));
        await dbContext.SaveChangesAsync(cancellationToken);
        await SyncAsync(ban.CommunityId, before | scopes, actor, cancellationToken);

        return BanSaveResult.Saved;
    }

    public async Task<bool> LiftAsync(int banId, string? reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        var ban = await Active().FirstOrDefaultAsync(item => item.Id == banId, cancellationToken);

        if (ban == null)
            return false;

        Lift(ban, reason, actor);
        await dbContext.SaveChangesAsync(cancellationToken);
        await SyncAsync(ban.CommunityId, ban.Scopes, actor, cancellationToken);

        return true;
    }

    public async Task<bool> LiftScopeAsync(long communityId, BanScopes scope, string? reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        if (!await LiftAsync(communityId, scope, reason, actor, cancellationToken))
            return false;

        await SyncAsync(communityId, scope, actor, cancellationToken);

        return true;
    }

    public async Task<Ban?> CaptureAsync(GameBanCommand? command, string? serverName, CancellationToken cancellationToken = default)
    {
        var communityId = SteamIdParser.Parse(command?.Player);

        if (command == null || communityId == null || command.Minutes < 0)
            return null;

        var now = clock.UtcNow;
        var actor = new BanActor(SteamIdParser.Parse(command.AdminCommunityId), command.AdminName);
        var endsAt = command.Minutes == 0 ? (DateTime?)null : now.AddMinutes(command.Minutes);
        var ban = await Active().From(BanScopes.Servers).FirstOrDefaultAsync(item => item.CommunityId == communityId.Value, cancellationToken);
        var created = ban == null;

        if (ban == null)
        {
            ban = new Ban
            {
                CommunityId = communityId.Value,
                Scopes = BanScopes.Servers,
                Source = BanSource.Game,
                GameServerName = Text.Clip(serverName, AppConsts.GameServerNameMaxLength),
                CreatedByCommunityId = actor.CommunityId,
                CreatedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength),
                CreatedAtUtc = now
            };

            dbContext.Set<Ban>().Add(ban);
            Notify(ban.CommunityId, BanNotices.Banned(ban.Scopes));
        }
        else
        {
            Narrow(ban, BanScopes.Servers);
            Updated(ban, actor);
        }

        ban.Name = Text.Clip(command.Name, AppConsts.LivePlayerNameMaxLength) ?? ban.Name ?? Text.Clip(await playerNameService.RealNameAsync(communityId.Value, cancellationToken), AppConsts.LivePlayerNameMaxLength);
        ban.Reason = Text.Clip(command.Reason, AppConsts.BanReasonMaxLength);
        ban.Command = Text.Clip(command.Command, AppConsts.BanCommandMaxLength);
        ban.EndsAtUtc = endsAt;

        await dbContext.SaveChangesAsync(cancellationToken);
        await alertService.ResolveAsync(ban.CommunityId, actor.CommunityId, cancellationToken);

        if (created)
            await alertService.LinkedAsync(ban, cancellationToken);

        return ban;
    }

    public async Task<bool> CaptureLiftAsync(GameUnbanCommand? command, CancellationToken cancellationToken = default)
    {
        var communityId = SteamIdParser.Parse(command?.Player);

        if (command == null || communityId == null)
            return false;

        var actor = new BanActor(SteamIdParser.Parse(command.AdminCommunityId), command.AdminName);

        return await LiftAsync(communityId.Value, BanScopes.Servers, null, actor, cancellationToken);
    }

    public async Task<Ban?> AttemptAsync(long communityId, CancellationToken cancellationToken = default)
    {
        var ban = await Active().From(BanScopes.Servers).Where(item => item.CommunityId == communityId).OrderBy(item => item.CreatedAtUtc).FirstOrDefaultAsync(cancellationToken);

        if (ban == null)
            return null;

        ban.Attempts++;
        ban.LastAttemptAtUtc = clock.UtcNow;
        await dbContext.SaveChangesAsync(cancellationToken);

        return ban;
    }

    public async Task<BanImport> ImportAsync(string? text, BanActor actor, CancellationToken cancellationToken = default)
    {
        var file = BanFileParser.Parse(text);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var now = clock.UtcNow;
        var ids = file.Bans.Select(item => item.CommunityId).ToList();
        var banned = await BannedAsync(ids, BanScopes.Servers, cancellationToken);
        var added = new List<Ban>();
        var unchanged = 0;

        foreach (var imported in file.Bans)
        {
            var bannedAt = imported.BannedOn.HasValue ? SiteTime.ToUtc(imported.BannedOn.Value, timeZone) : now;
            var endsAt = imported.Minutes > 0 ? bannedAt.AddMinutes(imported.Minutes) : imported.ExpiresOn.HasValue ? SiteTime.ToUtc(imported.ExpiresOn.Value, timeZone) : (DateTime?)null;

            if (banned.Contains(imported.CommunityId) || endsAt <= now || !SteamIds.IsValid(imported.CommunityId))
            {
                unchanged++;
                continue;
            }

            var ban = new Ban
            {
                CommunityId = imported.CommunityId,
                Name = imported.Name ?? Text.Clip(await playerNameService.RealNameAsync(imported.CommunityId, cancellationToken), AppConsts.LivePlayerNameMaxLength),
                Reason = imported.Reason,
                Scopes = BanScopes.Servers,
                Source = BanSource.Import,
                CreatedByCommunityId = actor.CommunityId,
                CreatedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength),
                CreatedAtUtc = bannedAt > now ? now : bannedAt,
                EndsAtUtc = endsAt
            };

            dbContext.Set<Ban>().Add(ban);
            added.Add(ban);
        }

        if (added.Count > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var ban in added)
        {
            await alertService.ResolveAsync(ban.CommunityId, actor.CommunityId, cancellationToken);
            await alertService.LinkedAsync(ban, cancellationToken);
        }

        return new BanImport(added.Count, unchanged, file.Invalid);
    }

    private IQueryable<Ban> Active()
    {
        return dbContext.Set<Ban>().Active(clock.UtcNow);
    }

    private IQueryable<Ban> Filtered(BanListQuery query)
    {
        var bans = dbContext.Set<Ban>().AsNoTracking();
        var now = clock.UtcNow;

        if (query.Scopes != BanScopes.None)
            bans = bans.From(query.Scopes);

        return query.Filter == BanListFilter.Active ? bans.Active(now) : bans.Ended(now);
    }

    private async Task<BanScopes> BlockedAsync(long communityId, int? exceptBanId, CancellationToken cancellationToken)
    {
        var scopes = await Active().AsNoTracking().Where(ban => ban.CommunityId == communityId && ban.Id != exceptBanId).Select(ban => ban.Scopes).ToListAsync(cancellationToken);

        return scopes.Join();
    }

    private async Task<bool> LiftAsync(long communityId, BanScopes scope, string? reason, BanActor actor, CancellationToken cancellationToken)
    {
        var bans = await Active().From(scope).Where(ban => ban.CommunityId == communityId).ToListAsync(cancellationToken);

        foreach (var ban in bans)
        {
            Narrow(ban, scope);
            Lift(ban, reason, actor);
        }

        if (bans.Count > 0)
            await dbContext.SaveChangesAsync(cancellationToken);

        return bans.Count > 0;
    }

    private void Narrow(Ban ban, BanScopes scope)
    {
        var others = ban.Scopes & ~scope;

        if (others == BanScopes.None)
            return;

        ban.Scopes &= scope;

        dbContext.Set<Ban>().Add(new Ban
        {
            CommunityId = ban.CommunityId,
            Name = ban.Name,
            Reason = ban.Reason,
            Scopes = others,
            Source = ban.Source,
            Command = ban.Command,
            GameServerName = ban.GameServerName,
            RelatedToBanId = ban.RelatedToBanId,
            ReportId = ban.ReportId,
            AbandonId = ban.AbandonId,
            IncidentId = ban.IncidentId,
            CreatedByCommunityId = ban.CreatedByCommunityId,
            CreatedByName = ban.CreatedByName,
            CreatedAtUtc = ban.CreatedAtUtc,
            EndsAtUtc = ban.EndsAtUtc,
            UpdatedByCommunityId = ban.UpdatedByCommunityId,
            UpdatedByName = ban.UpdatedByName,
            UpdatedAtUtc = ban.UpdatedAtUtc
        });
    }

    private void Notify(long communityId, IEnumerable<NotificationMessage> messages)
    {
        foreach (var message in messages)
            notifications.Send(communityId, message);
    }

    private void Updated(Ban ban, BanActor actor)
    {
        ban.UpdatedByCommunityId = actor.CommunityId;
        ban.UpdatedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength);
        ban.UpdatedAtUtc = clock.UtcNow;
    }

    private void Lift(Ban ban, string? reason, BanActor actor)
    {
        ban.LiftedByCommunityId = actor.CommunityId;
        ban.LiftedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength);
        ban.LiftedAtUtc = clock.UtcNow;
        ban.LiftReason = Text.Clip(reason, AppConsts.BanLiftReasonMaxLength);
        Notify(ban.CommunityId, BanNotices.Lifted(ban.Scopes));
    }

    private async Task SyncAsync(long communityId, BanScopes scopes, BanActor actor, CancellationToken cancellationToken)
    {
        if (scopes.HasFlag(BanScopes.Servers) && actor.CommunityId is { } administrator)
            await remoteCommandService.QueueInternalAsync(administrator, actor.Name, $"{AppConsts.BanSyncCommand} {communityId}", cancellationToken);
    }
}
