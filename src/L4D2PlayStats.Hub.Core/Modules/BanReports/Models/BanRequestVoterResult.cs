using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

/// <summary>
/// The vote of a player on a ban request.
/// </summary>
public class BanRequestVoterResult
{
    /// <summary>The player who voted.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>True for a vote in favor of the ban; false for a vote against. Absent when the vote was annulled, as the page of the request shows annulled votes without their side.</summary>
    /// <example>true</example>
    public bool? InFavor { get; init; }

    /// <summary>True when the administration annulled the vote, so it does not count.</summary>
    /// <example>false</example>
    public required bool IsAnnulled { get; init; }

    /// <summary>When the player voted or last changed the vote, in UTC.</summary>
    public required DateTime VotedAt { get; init; }
}
