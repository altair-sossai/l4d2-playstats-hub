using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Models;
using L4D2PlayStats.Hub.Core.Modules.Penalties.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Penalties.Services;

public class PenaltyService(HubDbContext dbContext, IClock clock, IPunishmentService punishmentService, IBanService banService) : IPenaltyService
{
    public async Task ApplyAsync(PenaltyOrder order, BanActor actor, CancellationToken cancellationToken = default)
    {
        if (order.Points > 0)
        {
            var details = new PunishmentDetails(order.Points, order.Reason, order.AppliesAtUtc, null)
            {
                AbandonId = order.Source.AbandonId,
                IncidentId = order.Source.IncidentId
            };

            await punishmentService.AddAsync(order.CommunityId, details, actor.CommunityId, cancellationToken);
        }

        if (order.BanInHours > 0)
        {
            var request = new BanRequest(order.CommunityId, order.Name, clock.UtcNow.AddHours(order.BanInHours), order.Reason)
            {
                AbandonId = order.Source.AbandonId,
                IncidentId = order.Source.IncidentId
            };

            await banService.AddAsync(request, actor, cancellationToken);
        }
    }

    public async Task RevokeAsync(PenaltySource source, string? reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        var punishments = await dbContext.Punishments
            .Where(punishment => punishment.AbandonId == source.AbandonId && punishment.IncidentId == source.IncidentId)
            .Select(punishment => punishment.Id)
            .ToListAsync(cancellationToken);

        var bans = await dbContext.Set<Ban>()
            .Where(ban => ban.AbandonId == source.AbandonId && ban.IncidentId == source.IncidentId)
            .Select(ban => ban.Id)
            .ToListAsync(cancellationToken);

        foreach (var punishmentId in punishments)
            await punishmentService.RevokeAsync(punishmentId, reason, actor.CommunityId, cancellationToken);

        foreach (var banId in bans)
            await banService.LiftAsync(banId, reason, actor, cancellationToken);
    }
}
