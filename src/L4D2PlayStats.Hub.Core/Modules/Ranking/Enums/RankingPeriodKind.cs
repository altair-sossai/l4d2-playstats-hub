namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;

/// <summary>
/// The kind of period a ranking is calculated for.
/// </summary>
public enum RankingPeriodKind
{
    /// <summary>A season: a block of a few months after which the ranking starts again from zero.</summary>
    Season,

    /// <summary>A calendar year: every match played in that year, across its seasons.</summary>
    Year,

    /// <summary>Every match ever played on the site.</summary>
    AllTime
}
