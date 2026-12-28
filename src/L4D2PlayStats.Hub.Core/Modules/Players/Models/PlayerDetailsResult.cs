using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Everything the player page of the site shows about a ranked player in a period.
/// </summary>
public class PlayerDetailsResult
{
    /// <summary>The period the details were calculated for.</summary>
    public required RankingPeriodResult Period { get; init; }

    /// <summary>Position, experience, patent and statistics of the player in the period.</summary>
    public required RankingEntryResult Ranking { get; init; }

    /// <summary>Names the player used in the matches of the period, the most used first.</summary>
    public required IReadOnlyList<PreviousNameResult> PreviousNames { get; init; }

    /// <summary>Result of every match of the player in the period, oldest first. A rage quit has its own value and counts as a loss in the totals.</summary>
    public required IReadOnlyList<MatchOutcome> MatchHistory { get; init; }

    /// <summary>Results by campaign, the most played first.</summary>
    public required IReadOnlyList<PlayerCampaignResult> Campaigns { get; init; }

    /// <summary>Players met in the period, with the record together and against, the most met first.</summary>
    public required IReadOnlyList<PlayerRelationResult> Relations { get; init; }

    /// <summary>The most recent matches of the period in which the player took part, newest first. A match the player left before the last map is included, without the player in its teams. The site sets how many matches are looked at.</summary>
    public required IReadOnlyList<MatchSummaryResult> RecentMatches { get; init; }

    /// <summary>Other Steam accounts that connected from the same address as the player. Absent when the site keeps them private or does not record connections.</summary>
    public IReadOnlyList<PlayerRelatedAccountResult>? RelatedAccounts { get; init; }
}
