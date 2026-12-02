namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

/// <summary>
/// The periods the ranking can be browsed by.
/// </summary>
public class RankingPeriodsResult
{
    /// <summary>
    /// The season in progress. The ranking endpoints use it when no period is given.
    /// </summary>
    public required RankingPeriodResult Current { get; init; }

    /// <summary>
    /// The periods offered by the period selector of the site, in its order: the seasons of the current year (newest first), every year with a season (newest first) and all time.
    /// </summary>
    public required IReadOnlyList<RankingPeriodResult> Periods { get; init; }

    /// <summary>
    /// Every season that has started, newest first, including those of past years that the selector groups under their year.
    /// </summary>
    public required IReadOnlyList<RankingPeriodResult> Seasons { get; init; }
}
