using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Seasons;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Queries;

public class RankingQuery(ISeasonService seasonService, IRankingService rankingService, ISiteClock siteClock) : IRankingQuery
{
    public async Task<RankingPeriodSelection?> PeriodAsync(int? seasonId, int? year, bool allTime, CancellationToken cancellationToken = default)
    {
        var catalog = await CatalogAsync(cancellationToken);

        if (allTime)
            return catalog with { AllTime = true };

        if (year != null)
            return catalog.Seasons.Any(season => season.StartsAt.Year == year) ? catalog with { Year = year } : null;

        var selected = seasonId == null ? catalog.CurrentSeason : catalog.Seasons.FirstOrDefault(season => season.Id == seasonId);

        return selected == null ? null : catalog with { Season = selected };
    }

    public async Task<RankingPeriodSelection> CurrentAsync(CancellationToken cancellationToken = default)
    {
        var catalog = await CatalogAsync(cancellationToken);

        return catalog with { Season = catalog.CurrentSeason };
    }

    public async Task<RankingPeriodsResult> PeriodsAsync(CancellationToken cancellationToken = default)
    {
        var catalog = await CatalogAsync(cancellationToken);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);

        return new RankingPeriodsResult
        {
            Current = RankingResults.Season(catalog.CurrentSeason, catalog.CurrentSeason, timeZone),
            Periods = [.. catalog.Options.Select(option => RankingResults.Option(option, catalog.CurrentSeason, timeZone))],
            Seasons = [.. catalog.Seasons.Select(season => RankingResults.Season(season, catalog.CurrentSeason, timeZone))]
        };
    }

    public async Task<RankingPeriodResult> PeriodResultAsync(RankingPeriodSelection period, CancellationToken cancellationToken = default)
    {
        var timeZone = await siteClock.ZoneAsync(cancellationToken);

        return RankingResults.Period(period, timeZone);
    }

    public Task<IReadOnlyList<RankingPlayer>> PlayersAsync(RankingPeriodSelection period, CancellationToken cancellationToken = default)
    {
        return period.Kind switch
        {
            RankingPeriodKind.AllTime => rankingService.AllTimeAsync(cancellationToken),
            RankingPeriodKind.Year => rankingService.YearAsync(period.Year!.Value, cancellationToken),
            _ => rankingService.SeasonAsync(period.Season!.Id, cancellationToken)
        };
    }

    public async Task<RankingBoard?> BoardAsync(int? seasonId, int? year, bool allTime, CancellationToken cancellationToken = default)
    {
        var period = await PeriodAsync(seasonId, year, allTime, cancellationToken);
        if (period == null)
            return null;

        var now = await seasonService.SiteNowAsync(cancellationToken);
        var players = await PlayersAsync(period, cancellationToken);

        return new RankingBoard { Period = period, Players = players, NextResetInDays = DaysUntil(period.CurrentSeason, now) };
    }

    public async Task<IReadOnlyList<RankingPlayer>> SortedAsync(RankingPeriodSelection period, PlayerResultProperty? orderBy, bool asc, CancellationToken cancellationToken = default)
    {
        var players = await PlayersAsync(period, cancellationToken);

        return PlayerSorting.Sort(players, orderBy, asc);
    }

    public async Task<Page<RankingEntryResult>> RankingAsync(RankingPeriodSelection period, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var players = await PlayersAsync(period, cancellationToken);

        return PageOf(players, page, pageSize);
    }

    public async Task<Page<RankingEntryResult>> PlayersAsync(RankingPeriodSelection period, PlayerResultProperty? orderBy, bool asc, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var players = await SortedAsync(period, orderBy, asc, cancellationToken);

        return PageOf(players, page, pageSize);
    }

    public async Task<MatchPeriodChoices> MatchPeriodsAsync(int? selectedSeasonId, CancellationToken cancellationToken = default)
    {
        var seasons = await seasonService.ListAsync(cancellationToken);
        var now = await seasonService.SiteNowAsync(cancellationToken);
        var started = seasons.Where(season => season.StartsAt <= now).ToList();

        return new MatchPeriodChoices(
            [.. started.Where(season => season.StartsAt.Year == now.Year || season.Id == selectedSeasonId)],
            [.. started.Select(season => season.StartsAt.Year).Distinct().OrderByDescending(value => value)],
            seasons.Count > 1);
    }

    private async Task<RankingPeriodSelection> CatalogAsync(CancellationToken cancellationToken)
    {
        var current = await seasonService.GetCurrentAsync(cancellationToken);
        var now = await seasonService.SiteNowAsync(cancellationToken);
        var seasons = await seasonService.ListAsync(cancellationToken);
        var started = seasons.Where(season => season.StartsAt <= current.StartsAt).ToList();
        var years = started.Select(season => season.StartsAt.Year).Distinct().OrderByDescending(value => value).ToList();

        var options = started
            .Where(season => season.StartsAt.Year == now.Year || season.Id == current.Id)
            .Select(season => new RankingPeriodOption { Season = season })
            .Concat(years.Select(value => new RankingPeriodOption { Year = value }))
            .Append(new RankingPeriodOption { AllTime = true })
            .ToList();

        return new RankingPeriodSelection { CurrentSeason = current, Seasons = started, Options = options };
    }

    private static Page<RankingEntryResult> PageOf(IReadOnlyList<RankingPlayer> players, int page, int pageSize)
    {
        return ResultPages.Requested(players, page, pageSize, RankingResults.Entry);
    }

    private static int DaysUntil(Season season, DateTime now)
    {
        return (int)Math.Ceiling((season.EndsAt - now).TotalDays);
    }
}
