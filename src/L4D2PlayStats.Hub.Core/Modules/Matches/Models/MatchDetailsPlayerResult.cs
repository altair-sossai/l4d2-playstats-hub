using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// A player of a team and the statistics of the player in the match.
/// </summary>
public class MatchDetailsPlayerResult
{
    /// <summary>The player.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>Statistics of the player added up over every map of the match.</summary>
    public required MatchPlayerStatisticsResult Statistics { get; init; }
}
