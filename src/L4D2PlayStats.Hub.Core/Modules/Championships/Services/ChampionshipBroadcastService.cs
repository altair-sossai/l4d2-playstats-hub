using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services;

public class ChampionshipBroadcastService(HubDbContext dbContext, IClock clock, IChampionshipLogService log) : IChampionshipBroadcastService
{
    public async Task AddAsync(int championshipId, string? title, string? url, long? addedBy, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);

        if (championship.Broadcasts.Count >= AppConsts.ChampionshipMaxBroadcasts)
            throw new ChampionshipException("The championship already has the most broadcasts allowed. Remove one before adding another.");

        var broadcast = new ChampionshipBroadcast
        {
            Title = Title(title),
            Url = Url(url),
            Order = championship.Broadcasts.Count == 0 ? 1 : championship.Broadcasts.Max(item => item.Order) + 1
        };

        championship.Broadcasts.Add(broadcast);
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, addedBy, "Added the broadcast {0}", broadcast.Title);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(int championshipId, int broadcastId, string? title, string? url, long? updatedBy, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);
        var broadcast = Find(championship, broadcastId);

        broadcast.Title = Title(title);
        broadcast.Url = Url(url);
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, updatedBy, "Changed the broadcast {0}", broadcast.Title);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task MoveAsync(int championshipId, int broadcastId, bool up, long? movedBy, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);
        var ordered = ChampionshipBroadcasts.Ordered(championship);
        var index = ordered.FindIndex(item => item.Id == broadcastId);

        if (index < 0)
            throw NotFound();

        var target = up ? index - 1 : index + 1;

        if (target < 0 || target >= ordered.Count)
            return;

        (ordered[index], ordered[target]) = (ordered[target], ordered[index]);

        for (var position = 0; position < ordered.Count; position++)
            ordered[position].Order = position + 1;

        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, movedBy, "Moved the broadcast {0}", ordered[target].Title);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int championshipId, int broadcastId, long? deletedBy, CancellationToken cancellationToken = default)
    {
        var championship = await LoadAsync(championshipId, cancellationToken);
        var broadcast = Find(championship, broadcastId);

        championship.Broadcasts.Remove(broadcast);
        dbContext.ChampionshipBroadcasts.Remove(broadcast);
        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championshipId, deletedBy, "Removed the broadcast {0}", broadcast.Title);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Championship> LoadAsync(int championshipId, CancellationToken cancellationToken)
    {
        return await dbContext.Championships.Include(championship => championship.Broadcasts).FirstOrDefaultAsync(championship => championship.Id == championshipId, cancellationToken)
               ?? throw new ChampionshipException("The championship was not found.");
    }

    private static ChampionshipBroadcast Find(Championship championship, int broadcastId)
    {
        return championship.Broadcasts.FirstOrDefault(broadcast => broadcast.Id == broadcastId) ?? throw NotFound();
    }

    private static string Title(string? title)
    {
        return Text.Clip(title, AppConsts.ChampionshipBroadcastTitleMaxLength) ?? throw new ChampionshipException("Enter the title of the broadcast.");
    }

    private static string Url(string? url)
    {
        return ChampionshipBroadcasts.Link(url) ?? throw new ChampionshipException("Enter the link of the broadcast.");
    }

    private static ChampionshipException NotFound()
    {
        return new ChampionshipException("The broadcast was not found.");
    }
}
