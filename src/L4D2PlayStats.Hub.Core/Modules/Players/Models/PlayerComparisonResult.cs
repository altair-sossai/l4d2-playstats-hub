using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Two ranked players side by side in a period, as the comparison on the player page of the site.
/// </summary>
public class PlayerComparisonResult
{
    /// <summary>The period the comparison was calculated for.</summary>
    public required RankingPeriodResult Period { get; init; }

    /// <summary>Position, experience, patent and statistics of the first player.</summary>
    public required RankingEntryResult First { get; init; }

    /// <summary>Position, experience, patent and statistics of the second player.</summary>
    public required RankingEntryResult Second { get; init; }

    /// <summary>Matches the two players played together and against each other. Absent when they never met in the period.</summary>
    public PlayerHeadToHeadResult? HeadToHead { get; init; }

    /// <summary>Results of both players by campaign, the most played first.</summary>
    public required IReadOnlyList<PlayerCampaignComparisonResult> Campaigns { get; init; }

    /// <summary>The most recent matches of the period in which either player took part, newest first. A match a player left before the last map is included, without that player in its teams.</summary>
    public required IReadOnlyList<MatchSummaryResult> RecentMatches { get; init; }
}
