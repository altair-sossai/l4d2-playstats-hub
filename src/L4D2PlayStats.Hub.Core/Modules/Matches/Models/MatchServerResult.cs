namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// The game server a match was played on.
/// </summary>
public class MatchServerResult
{
    /// <summary>Public identifier of the game server. Use it as the <c>server</c> parameter of <c>GET /api/v1/matches</c>. Absent when the server has none.</summary>
    /// <example>competitive-1</example>
    public string? PublicId { get; init; }

    /// <summary>Name of the game server, as set by the administrators of the site. Absent when the server has none.</summary>
    /// <example>Competitive #1</example>
    public string? Name { get; init; }
}
