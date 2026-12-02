using L4D2PlayStats.Hub.Core.Modules.Community.Enums;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Community.Models;

/// <summary>
/// A vote of the community ranking: a player was shown two other players and said which one plays better, or that both are at the same level.
/// </summary>
public class CommunityVoteEntryResult
{
    /// <summary>Identifier of the vote. Newer votes have higher identifiers.</summary>
    /// <example>4821</example>
    public required long Id { get; init; }

    /// <summary>The player who voted. Absent when the site keeps the voters anonymous.</summary>
    public PlayerReferenceResult? Voter { get; init; }

    /// <summary>The player shown on the left.</summary>
    public required PlayerReferenceResult Left { get; init; }

    /// <summary>The player shown on the right.</summary>
    public required PlayerReferenceResult Right { get; init; }

    /// <summary>The answer of the voter: <c>Left</c> or <c>Right</c> for the player who plays better, <c>SameLevel</c> when both are at the same level.</summary>
    /// <example>Left</example>
    public required CommunityVoteOutcome Outcome { get; init; }

    /// <summary>When the vote was made, in UTC.</summary>
    public required DateTime VotedAt { get; init; }
}
