using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

/// <summary>
/// A request for the ban of a player, written by another player, as its public page shows it. Only requests made public by the administration (when it opens a vote or closes them) can be read.
/// </summary>
public class BanRequestResult
{
    /// <summary>Identifier of the request.</summary>
    /// <example>5</example>
    public required int Id { get; init; }

    /// <summary>The player the request asks to ban.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>Where the request is.</summary>
    /// <example>Voting</example>
    public required BanReportStatus Status { get; init; }

    /// <summary>What the player did, in the words of who asked for the ban.</summary>
    /// <example>Kept team killing in the second map.</example>
    public required string Reason { get; init; }

    /// <summary>The player who asked for the ban.</summary>
    public required PlayerReferenceResult RequestedBy { get; init; }

    /// <summary>When the request was written, in UTC.</summary>
    public required DateTime RequestedAt { get; init; }

    /// <summary>Number of matches the two players played in the same team.</summary>
    /// <example>3</example>
    public required int MatchesTogether { get; init; }

    /// <summary>Number of matches the two players played in opposite teams.</summary>
    /// <example>1</example>
    public required int MatchesAgainst { get; init; }

    /// <summary>When the last match of the two players was played, in UTC. Absent when they never played together or against each other.</summary>
    public DateTime? LastMatchAt { get; init; }

    /// <summary>The ban proposed for the vote, or the ban applied. Absent before a vote is opened, unless the player was banned.</summary>
    public BanProposalResult? Proposal { get; init; }

    /// <summary>The vote of the community. Absent when no vote was opened.</summary>
    public BanRequestVotingResult? Voting { get; init; }

    /// <summary>Answer written by the administration. Absent when there is none.</summary>
    /// <example>Banned for a week after the vote.</example>
    public string? Answer { get; init; }

    /// <summary>When the request was closed, in UTC. Absent while it is open.</summary>
    public DateTime? ClosedAt { get; init; }
}
