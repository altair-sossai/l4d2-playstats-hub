using L4D2PlayStats.Hub.Core.Modules.Live.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Models;

/// <summary>
/// What is happening now in a game server, as the live page shows it. The site shows the game a few seconds late (the delay chosen by the administration), so the players of a match cannot use it to spy on the other team.
/// </summary>
public class ServerLiveResult
{
    /// <summary>The server and what it is playing.</summary>
    public required ServerResult Server { get; init; }

    /// <summary>State of the round. Absent when the server has not reported it recently.</summary>
    public LiveRoundResult? Round { get; init; }

    /// <summary>Scores of the match. Absent when the server has not reported them recently.</summary>
    public LiveScoreboardResult? Scoreboard { get; init; }

    /// <summary>Players of the survivor team, in the order of their characters. Empty while the server does not answer.</summary>
    public required IReadOnlyList<LiveSurvivorResult> Survivors { get; init; }

    /// <summary>Players of the infected team, from the least to the most damage. Empty while the server does not answer.</summary>
    public required IReadOnlyList<LiveInfectedResult> Infected { get; init; }

    /// <summary>Spectators, by name. Empty while the server does not answer.</summary>
    public required IReadOnlyList<LivePlayerResult> Spectators { get; init; }

    /// <summary>Settings for the program that broadcasts the matches of this server. Absent when the administration did not set a delay for the broadcast.</summary>
    public ServerBroadcastResult? Broadcast { get; init; }
}
