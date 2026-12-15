using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services;

public class ChampionshipGameLinkService(HubDbContext dbContext, IClock clock, IChampionshipLoadService loader, IChampionshipLogService log) : IChampionshipGameLinkService
{
    public async Task SaveAsync(int seriesId, IReadOnlyList<ChampionshipGameLinkForm> links, long? savedBy, CancellationToken cancellationToken = default)
    {
        var (championship, stage, series) = await loader.SeriesAsync(seriesId, cancellationToken);
        var wanted = new Dictionary<int, List<(ChampionshipGameLinkType Type, string Url)>>();

        foreach (var link in links)
        {
            var game = series.Games.FirstOrDefault(item => item.Id == link.GameId) ?? throw new ChampionshipException("The game was not found.");

            if (!Enum.IsDefined(link.Type))
                throw new ChampionshipException("Choose the type of the link.");

            var url = ChampionshipGameLinks.Link(link.Type, link.Url);

            if (url == null)
                continue;

            if (!wanted.TryGetValue(game.Id, out var list))
                wanted[game.Id] = list = [];

            if (list.Any(item => item.Url.Equals(url, StringComparison.OrdinalIgnoreCase)))
                continue;

            if (list.Count >= AppConsts.ChampionshipMaxGameLinks)
                throw new ChampionshipException("A game has at most five links. Remove one before adding another.");

            list.Add((link.Type, url));
        }

        var changed = false;

        foreach (var game in series.Games)
        {
            var current = ChampionshipGameLinks.Ordered(game);
            var next = wanted.GetValueOrDefault(game.Id) ?? [];

            if (current.Select(link => (link.Type, link.Url)).SequenceEqual(next))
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
