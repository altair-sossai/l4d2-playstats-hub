using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services;

public class ChampionshipGameLinkService(HubDbContext dbContext, IClock clock, IChampionshipLoadService loader, IChampionshipLogService log) : IChampionshipGameLinkService
{
    public async Task SaveAsync(int seriesId, IReadOnlyList<ChampionshipGameLinkForm> links, long? savedBy, CancellationToken cancellationToken = default)
    {
        var (championship, stage, series) = await loader.SeriesAsync(seriesId, cancellationToken);

        if (links.Any(link => series.Games.All(game => game.Id != link.GameId)))
            throw new ChampionshipException("The game was not found.");

        var wanted = links
            .GroupBy(link => link.GameId)
            .ToDictionary(group => group.Key, group => RecordingLinks.Filled(group.Select(link => new RecordingLink(link.Type, link.Url ?? string.Empty))));

        if (wanted.Values.Select(RecordingLinks.Error).FirstOrDefault(message => message != null) is { } error)
            throw new ChampionshipException(error);

        var changed = false;

        foreach (var game in series.Games)
        {
            var current = ChampionshipGameLinks.Ordered(game);
            var next = wanted.GetValueOrDefault(game.Id) ?? [];

            if (current.Select(link => new RecordingLink(link.Type, link.Url)).SequenceEqual(next))
                continue;

            dbContext.ChampionshipGameLinks.RemoveRange(current);
            game.Links.Clear();
            game.Links.AddRange(next.Select((link, index) => new ChampionshipGameLink { Type = link.Type, Url = link.Url, Order = index + 1 }));
            changed = true;
        }

        if (!changed)
            return;

        championship.UpdatedAtUtc = clock.UtcNow;

        log.Add(championship.Id, savedBy, "Changed the links of the games of {0}", ChampionshipSeriesService.Title(championship, stage, series));
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
