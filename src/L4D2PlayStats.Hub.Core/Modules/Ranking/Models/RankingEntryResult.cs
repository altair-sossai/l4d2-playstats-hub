using L4D2PlayStats.Hub.Core.Modules.Patents.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

/// <summary>
/// A player in the ranking of a period: position, experience, patent and statistics.
/// </summary>
public class RankingEntryResult
{
    /// <summary>
    /// Position in the ranking of the period, starting at 1. Players are ordered by experience, then by more wins, fewer losses, more SI MVP awards and more CI MVP awards. Only players with at least the minimum number of games set by the site are ranked.
    /// </summary>
    /// <example>1</example>
    public required int Position { get; init; }

    /// <summary>
    /// The player.
    /// </summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>
    /// Experience points (XP) in the period. Each win adds points and each loss removes points, MVP awards and tank wipes add points, a rage quit removes points and punishments are subtracted; the amounts are listed by <c>GET /api/v1/patents</c>. Experience never goes below 0. For years and all time it is calculated over every match of the period as if it were one long season.
    /// </summary>
    /// <example>1245</example>
    public required decimal Experience { get; init; }

    /// <summary>
    /// Experience gained (positive) or lost (negative) in the most recent match of the period. Present only for the players who took part in that match.
    /// </summary>
    /// <example>93</example>
    public decimal? ExperienceChange { get; init; }

    /// <summary>
    /// Patent (rank insignia) the experience reaches and the progress towards the next one. The site shows patents in the season ranking; for years and all time they are calculated from the experience of the whole period.
    /// </summary>
    public required PatentProgressResult Patent { get; init; }

    /// <summary>
    /// Totals of the player in the period.
    /// </summary>
    public required PlayerStatisticsResult Statistics { get; init; }
}
