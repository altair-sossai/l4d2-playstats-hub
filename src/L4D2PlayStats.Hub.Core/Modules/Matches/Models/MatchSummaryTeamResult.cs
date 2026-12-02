using L4D2PlayStats.Hub.Core.Modules.Matches.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// A team of a match and its final score.
/// </summary>
public class MatchSummaryTeamResult
{
    /// <summary>Letter of the team.</summary>
    public required MatchTeamCode Code { get; init; }

    /// <summary>Final score of the team: the points of every map of the match added up.</summary>
    /// <example>2850</example>
    public required int Score { get; init; }

    /// <summary>Players of the team on the last map, in the order the match recorded them, the same players and order as the team in <c>GET /api/v1/matches/{id}</c>. Empty when the statistics of the last map do not have both round halves.</summary>
    public required IReadOnlyList<PlayerReferenceResult> Players { get; init; }
}
