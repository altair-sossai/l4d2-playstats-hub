namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Matches the two compared players played together and against each other, from the point of view of the first player.
/// </summary>
public class PlayerHeadToHeadResult
{
    /// <summary>Matches in which both players were on the same team.</summary>
    public required PlayerRecordResult Together { get; init; }

    /// <summary>Matches in which the players were on opposite teams: a win means the first player beat the second one.</summary>
    public required PlayerRecordResult Against { get; init; }
}
