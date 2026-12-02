namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Wins and losses of matches played in a given situation, such as on the same team as another player.
/// </summary>
public class PlayerRecordResult
{
    /// <summary>Matches played: wins plus losses.</summary>
    public required int Games { get; init; }

    /// <summary>Matches won.</summary>
    public required int Wins { get; init; }

    /// <summary>Matches lost.</summary>
    public required int Losses { get; init; }

    /// <summary>Wins divided by games, from 0 to 1. 0 when there are no games.</summary>
    /// <example>0.6</example>
    public required decimal WinRate { get; init; }
}
