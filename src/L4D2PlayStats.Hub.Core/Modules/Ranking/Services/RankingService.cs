using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Matches.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Patents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Services;

public class RankingService(
    HubDbContext dbContext,
    HubState hubState,
    IMemoryCache memoryCache,
    ISeasonService seasonService,
    IPunishmentService punishmentService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    IPlayerNameService playerNameService,
    IPatentService patentService) : IRankingService
{
    public Task<IReadOnlyList<RankingPlayer>> SeasonAsync(int seasonId, CancellationToken cancellationToken = default)
    {
        return CachedAsync($"season_{seasonId}", async () =>
        {
            var season = await seasonService.FindAsync(seasonId, cancellationToken);
            var timeZone = await siteClock.ZoneAsync(cancellationToken);
            var punishments = season == null ? [] : await PunishmentsAsync(RankingResults.Season(season, season, timeZone), cancellationToken);
            var matches = await LoadAsync(dbContext.Matches.Where(m => m.SeasonId == seasonId), cancellationToken);

            return await CalculateAsync(matches, punishments, cancellationToken);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<RankingPlayer>> CurrentAsync(CancellationToken cancellationToken = default)
    {
        var season = await seasonService.GetCurrentAsync(cancellationToken);

        return await SeasonAsync(season.Id, cancellationToken);
    }

    public Task<IReadOnlyList<RankingPlayer>> YearAsync(int year, CancellationToken cancellationToken = default)
    {
        return CachedAsync($"year_{year}", async () =>
        {
            var punishments = await PunishmentsAsync(RankingResults.Year(year, await siteClock.ZoneAsync(cancellationToken)), cancellationToken);
            var matches = await LoadAsync(dbContext.Matches.InYear(year), cancellationToken);

            return await CalculateAsync(matches, punishments, cancellationToken);
        }, cancellationToken);
    }

    public Task<IReadOnlyList<RankingPlayer>> AllTimeAsync(CancellationToken cancellationToken = default)
    {
        return CachedAsync("all_time", async () =>
        {
            var punishments = await punishmentService.TotalsAsync(null, null, cancellationToken);
            var matches = await LoadAsync(dbContext.Matches, cancellationToken);

            return await CalculateAsync(matches, punishments, cancellationToken);
        }, cancellationToken);
    }

    public Task<int> CountSeasonMatchesAsync(int seasonId, CancellationToken cancellationToken = default)
    {
        return dbContext.Matches.CountAsync(m => m.SeasonId == seasonId && m.CountsForRanking, cancellationToken);
    }

    private Task<Dictionary<long, int>> PunishmentsAsync(RankingPeriodResult period, CancellationToken cancellationToken)
    {
        return punishmentService.TotalsAsync(period.StartsAt, period.EndsAt, cancellationToken);
    }

    private async Task<List<RankingMatch>> LoadAsync(IQueryable<Match> query, CancellationToken cancellationToken)
    {
        query = query.Where(m => m.CountsForRanking);

        var matches = await query
            .AsNoTracking()
            .Include(m => m.Players)
            .OrderBy(m => m.LastFileDate)
            .ThenBy(m => m.Id)
            .AsSplitQuery()
            .ToListAsync(cancellationToken);

        var abandons = await punishmentService.ChargedAbandonsAsync(cancellationToken);

        return [.. matches.Select(m => new RankingMatch(m.Id, m.Campaign, m.Players)
        {
            ChargedAbandons = abandons.Where(abandon => IsFrom(abandon, m)).Select(abandon => abandon.CommunityId).ToHashSet()
        })];
    }

    private static bool IsFrom(ChargedAbandon abandon, Match match)
    {
        return abandon.GameServerId == match.GameServerId && abandon.LeftAtUtc >= match.StartedAtUtc && abandon.LeftAtUtc <= match.EndedAtUtc;
    }

    private async Task<IReadOnlyList<RankingPlayer>> CalculateAsync(List<RankingMatch> matches, IReadOnlyDictionary<long, int> punishments, CancellationToken cancellationToken)
    {
        var settings = await settingsService.GetAsync<RankingSettings>(cancellationToken);
        var players = RankingCalculator.Calculate(matches, punishments, settings);
        var patents = await patentService.ScaleAsync(cancellationToken);
        var names = await playerNameService.DisplayNamesAsync(cancellationToken);

        foreach (var player in players)
        {
            player.DisplayName = names.GetValueOrDefault(player.CommunityId);
            player.Patents = patents;
        }

        return players;
    }

    private async Task<T> CachedAsync<T>(string scope, Func<Task<T>> factory, CancellationToken cancellationToken)
    {
        var changes = hubState.DataChangeToken;
        var key = $"ranking_{scope}_{hubState.DataVersion}";

        if (memoryCache.TryGetValue(key, out T? cached))
            return cached!;

        var gate = hubState.Gate($"ranking_{scope}");

        await using (await gate.LockAsync(cancellationToken))
        {
            if (memoryCache.TryGetValue(key, out cached))
                return cached!;

            var value = await factory();
            var options = new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(AppConsts.RankingCacheInMinutes) };

            memoryCache.Set(key, value, options.AddExpirationToken(changes));

            return value;
        }
    }
}
