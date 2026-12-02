using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

/// <summary>
/// A period the ranking can be calculated for: a season, a calendar year or all time.
/// </summary>
public class RankingPeriodResult
{
    /// <summary>
    /// Kind of the period. Use it with <c>seasonId</c> or <c>year</c> to ask for this period: <c>?season={seasonId}</c>, <c>?year={year}</c> or <c>?period=all-time</c>.
    /// </summary>
    /// <example>Season</example>
    public required RankingPeriodKind Kind { get; init; }

    /// <summary>
    /// Identifier of the season, the value of the <c>season</c> parameter. Present only when <c>kind</c> is <c>Season</c>.
    /// </summary>
    /// <example>12</example>
    public int? SeasonId { get; init; }

    /// <summary>
    /// Calendar year, the value of the <c>year</c> parameter. Present only when <c>kind</c> is <c>Year</c>.
    /// </summary>
    /// <example>2026</example>
    public int? Year { get; init; }

    /// <summary>
    /// When the period starts, in UTC. Seasons and years follow the calendar of the time zone of the site, so the UTC instant may fall on the evening before. Absent for all time.
    /// </summary>
    public DateTime? StartsAt { get; init; }

    /// <summary>
    /// When the period ends (exclusive), in UTC. For the current season it is the moment the ranking is reset. Absent for all time.
    /// </summary>
    public DateTime? EndsAt { get; init; }

    /// <summary>
    /// True for the season in progress, the one shown by default.
    /// </summary>
    public required bool IsCurrent { get; init; }
}
