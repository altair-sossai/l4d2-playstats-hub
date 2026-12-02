namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// How a player did with and against another player in the period.
/// </summary>
public class PlayerRelationResult
{
    /// <summary>The other player.</summary>
    public required PlayerReferenceResult Player { get; init; }

    /// <summary>Position of the other player in the ranking of the period. Absent when the other player is not ranked.</summary>
    public int? Position { get; init; }

    /// <summary>Matches in which both players were on the same team, from the point of view of the player asked for.</summary>
    public required PlayerRecordResult Together { get; init; }

    /// <summary>Matches in which the players were on opposite teams, from the point of view of the player asked for: a win means the player asked for beat the other one.</summary>
    public required PlayerRecordResult Against { get; init; }
}
