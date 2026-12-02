using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;

/// <summary>
/// Reads the ranking of the players for a season, a year or all time. Shared by the pages and the public API.
/// </summary>
public interface IRankingQuery
{
    /// <summary>Resolves the period asked for: the current season when nothing is given, a started season by id, a year with seasons, or all time. Null when the season or the year does not exist.</summary>
    Task<RankingPeriodSelection?> PeriodAsync(int? seasonId, int? year, bool allTime, CancellationToken cancellationToken = default);
    /// <summary>The current season as a period.</summary>
    Task<RankingPeriodSelection> CurrentAsync(CancellationToken cancellationToken = default);
    /// <summary>The periods the ranking can be browsed by, as offered by the period selector.</summary>
    Task<RankingPeriodsResult> PeriodsAsync(CancellationToken cancellationToken = default);
    /// <summary>The seasons and years offered by the period selector of the matches page: the started seasons of the current year plus the selected one, every year with a started season (the newest first), and whether there is more than one season to choose from. The matches page keeps the season and ignores the year when both are asked for; <c>GET /api/v1/matches</c> answers 400 instead.</summary>
    Task<MatchPeriodChoices> MatchPeriodsAsync(int? selectedSeasonId, CancellationToken cancellationToken = default);
    /// <summary>The period as a neutral result, with its dates in UTC.</summary>
    Task<RankingPeriodResult> PeriodResultAsync(RankingPeriodSelection period, CancellationToken cancellationToken = default);
    /// <summary>Every ranked player of the period, in ranking order. Cached until the data changes.</summary>
    Task<IReadOnlyList<RankingPlayer>> PlayersAsync(RankingPeriodSelection period, CancellationToken cancellationToken = default);
    /// <summary>The ranking of the period with the days left until the current season is reset. Null when the period does not exist.</summary>
    Task<RankingBoard?> BoardAsync(int? seasonId, int? year, bool allTime, CancellationToken cancellationToken = default);
    /// <summary>Every ranked player of the period sorted by a statistic, or in ranking order when no statistic is given.</summary>
    Task<IReadOnlyList<RankingPlayer>> SortedAsync(RankingPeriodSelection period, PlayerResultProperty? orderBy, bool asc, CancellationToken cancellationToken = default);
    /// <summary>A page of the ranking of the period, in ranking order.</summary>
    Task<Page<RankingEntryResult>> RankingAsync(RankingPeriodSelection period, int page, int pageSize, CancellationToken cancellationToken = default);
    /// <summary>A page of the ranked players of the period sorted by a statistic, or in ranking order when no statistic is given.</summary>
    Task<Page<RankingEntryResult>> PlayersAsync(RankingPeriodSelection period, PlayerResultProperty? orderBy, bool asc, int page, int pageSize, CancellationToken cancellationToken = default);
}
