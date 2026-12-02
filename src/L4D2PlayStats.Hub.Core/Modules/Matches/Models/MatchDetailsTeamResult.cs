using L4D2PlayStats.Hub.Core.Modules.Matches.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// A team of a match with the statistics of each player, as the match page of the site shows.
/// </summary>
public class MatchDetailsTeamResult
{
    /// <summary>Letter of the team.</summary>
    public required MatchTeamCode Code { get; init; }

    /// <summary>Final score of the team: the points of every map of the match added up.</summary>
    /// <example>2850</example>
    public required int Score { get; init; }

    /// <summary>Players of the team on the last map, in the order the match recorded them, the same players and order as the team in <c>GET /api/v1/matches</c>.</summary>
    public required IReadOnlyList<MatchDetailsPlayerResult> Players { get; init; }

    /// <summary>Statistics of the players of the team added up.</summary>
    public required MatchPlayerStatisticsResult Totals { get; init; }
}
