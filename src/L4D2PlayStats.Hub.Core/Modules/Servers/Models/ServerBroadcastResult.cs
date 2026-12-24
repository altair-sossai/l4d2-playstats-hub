namespace L4D2PlayStats.Hub.Core.Modules.Servers.Models;

/// <summary>
/// What the administration set for the program that broadcasts the matches of a game server from inside the game.
/// </summary>
public class ServerBroadcastResult
{
    /// <summary>Delay, in seconds, the broadcast should stay behind the game, so that nobody watching it can tell a team where the other team is.</summary>
    /// <example>120</example>
    public required int DelayInSeconds { get; init; }
}
