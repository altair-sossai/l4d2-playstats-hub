using System.Globalization;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Models;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Punishments.Services;

public class PunishmentService(HubDbContext dbContext, HubState hubState, IClock clock, INotificationService notifications) : IPunishmentService
{
    public Task<Dictionary<long, int>> TotalsAsync(DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Punishments.AsNoTracking().Where(p => p.Status == PunishmentStatus.Active);

        if (fromUtc != null)
            query = query.Where(p => p.AppliesAtUtc >= fromUtc);

        if (toUtc != null)
            query = query.Where(p => p.AppliesAtUtc < toUtc);

        return query
            .GroupBy(p => p.CommunityId)
            .Select(group => new { CommunityId = group.Key, Points = group.Sum(p => p.Points) })
            .ToDictionaryAsync(total => total.CommunityId, total => total.Points, cancellationToken);
    }

    public Task<List<ChargedAbandon>> ChargedAbandonsAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Punishments
            .AsNoTracking()
            .Where(punishment => punishment.Status == PunishmentStatus.Active)
            .Join(dbContext.Abandons, punishment => punishment.AbandonId, abandon => abandon.Id, (_, abandon) => new ChargedAbandon(abandon.CommunityId, abandon.GameServerId, abandon.LeftAtUtc))
            .ToListAsync(cancellationToken);
    }

    public Task<Page<Punishment>> PageAsync(PunishmentListQuery query, int page, int size, CancellationToken cancellationToken = default)
    {
        return NewestFirst(Filtered(query)).ToPageAsync(page, size, cancellationToken);
    }

    public Task<int> PointsAsync(PunishmentListQuery query, CancellationToken cancellationToken = default)
    {
        return Filtered(query).SumAsync(p => p.Points, cancellationToken);
    }

    public Task<List<Punishment>> HistoryAsync(long communityId, bool includeHidden, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Punishments.AsNoTracking().Where(p => p.CommunityId == communityId);

        if (!includeHidden)
            query = query.Where(p => p.Status != PunishmentStatus.Hidden);

        return NewestFirst(query).ToListAsync(cancellationToken);
    }

    public async Task<PunishmentSaveResult> AddAsync(long communityId, PunishmentDetails details, long? actor, CancellationToken cancellationToken = default)
    {
        if (!SteamIds.IsValid(communityId))
            return PunishmentSaveResult.InvalidPlayer;

        var invalid = await InvalidAsync(details, cancellationToken);
        if (invalid != null)
            return invalid.Value;

        var punishment = new Punishment
        {
            CommunityId = communityId,
            Status = PunishmentStatus.Active,
            AbandonId = details.AbandonId,
            IncidentId = details.IncidentId,
            CreatedByCommunityId = actor,
            CreatedAtUtc = clock.UtcNow
        };

        Apply(punishment, details);

        dbContext.Punishments.Add(punishment);
        notifications.Send(communityId, new NotificationMessage(NotificationTopic.Punishments, "You lost {0} experience points: {1}", PlayerPath(communityId), punishment.Points, punishment.Reason));

        await SaveAsync(cancellationToken);

        return PunishmentSaveResult.Saved;
    }

    public async Task<PunishmentSaveResult> EditAsync(int id, PunishmentDetails details, long? actor, CancellationToken cancellationToken = default)
    {
        var punishment = await dbContext.Punishments.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (punishment == null || !punishment.Counts())
            return PunishmentSaveResult.NotFound;

        var invalid = await InvalidAsync(details, cancellationToken);
        if (invalid != null)
            return invalid.Value;

        Apply(punishment, details);

        punishment.UpdatedByCommunityId = actor;
        punishment.UpdatedAtUtc = clock.UtcNow;

        notifications.Send(punishment.CommunityId, new NotificationMessage(NotificationTopic.Punishments, "A punishment of yours was changed: you lose {0} experience points.", PlayerPath(punishment.CommunityId), punishment.Points));

        await SaveAsync(cancellationToken);

        return PunishmentSaveResult.Saved;
    }

    public Task<bool> RevokeAsync(int id, string? reason, long? actor, CancellationToken cancellationToken = default)
    {
        return RemoveAsync(id, PunishmentStatus.Revoked, reason, actor, cancellationToken);
    }

    public Task<bool> HideAsync(int id, string? reason, long? actor, CancellationToken cancellationToken = default)
    {
        return RemoveAsync(id, PunishmentStatus.Hidden, reason, actor, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var punishment = await dbContext.Punishments.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (punishment == null)
            return false;

        if (punishment.Counts())
            Returned(punishment);

        dbContext.Punishments.Remove(punishment);

        await SaveAsync(cancellationToken);

        return true;
    }

    private async Task<bool> RemoveAsync(int id, PunishmentStatus status, string? reason, long? actor, CancellationToken cancellationToken)
    {
        var punishment = await dbContext.Punishments.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (punishment == null || punishment.Status >= status)
            return false;

        if (punishment.Counts())
            Returned(punishment);

        punishment.Status = status;
        punishment.RemovedByCommunityId = actor;
        punishment.RemovedAtUtc = clock.UtcNow;
        punishment.RemovalReason = Text.Clip(reason, AppConsts.PunishmentReasonMaxLength) ?? punishment.RemovalReason;

        await SaveAsync(cancellationToken);

        return true;
    }

    private async Task<PunishmentSaveResult?> InvalidAsync(PunishmentDetails details, CancellationToken cancellationToken)
    {
        if (details.Points is < 1 or > AppConsts.MaxScore)
            return PunishmentSaveResult.InvalidPoints;

        if (Text.Clip(details.Reason, AppConsts.PunishmentReasonMaxLength) == null)
            return PunishmentSaveResult.InvalidReason;

        if (details.AppliesAtUtc > clock.UtcNow)
            return PunishmentSaveResult.InvalidDate;

        if (details.MatchId != null && !await dbContext.Set<Match>().AnyAsync(m => m.Id == details.MatchId, cancellationToken))
            return PunishmentSaveResult.InvalidMatch;

        return null;
    }

    private static void Apply(Punishment punishment, PunishmentDetails details)
    {
        punishment.Points = details.Points;
        punishment.Reason = Text.Clip(details.Reason, AppConsts.PunishmentReasonMaxLength);
        punishment.AppliesAtUtc = details.AppliesAtUtc;
        punishment.MatchId = details.MatchId;
    }

    private void Returned(Punishment punishment)
    {
        notifications.Send(punishment.CommunityId, new NotificationMessage(NotificationTopic.Punishments, "A punishment of yours was removed: you got {0} experience points back.", PlayerPath(punishment.CommunityId), punishment.Points));
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
        hubState.DataChanged();
    }

    private IQueryable<Punishment> Filtered(PunishmentListQuery query)
    {
        var punishments = dbContext.Punishments.AsNoTracking();
        var profiles = dbContext.PlayerProfiles;

        punishments = query.Filter == PunishmentListFilter.Active
            ? punishments.Where(p => p.Status == PunishmentStatus.Active)
            : punishments.Where(p => p.Status != PunishmentStatus.Active);

        return query.Search.Apply(
            punishments,
            p => p.CommunityId,
            p => profiles.Where(profile => profile.CommunityId == p.CommunityId).Select(profile => profile.DisplayName ?? profile.Name).FirstOrDefault(),
            p => p.Reason);
    }

    private static IQueryable<Punishment> NewestFirst(IQueryable<Punishment> query)
    {
        return query.OrderByDescending(p => p.AppliesAtUtc).ThenByDescending(p => p.Id);
    }

    private static string PlayerPath(long communityId)
    {
        return $"{AppConsts.PlayerPathPrefix}{communityId.ToString(CultureInfo.InvariantCulture)}";
    }
}
