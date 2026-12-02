using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Models;

/// <summary>
/// A game server of the site and what it is playing right now, as the servers page shows it. Only the servers turned on by the administration are listed.
/// </summary>
public class ServerResult
{
    /// <summary>Identifier of the server, used in the addresses of the API and of the site, such as <c>/servers/{publicId}</c>.</summary>
    /// <example>main</example>
    public required string PublicId { get; init; }

    /// <summary>Name of the server: the hostname the game server reports while it is connected, or else the name given by the administration.</summary>
    /// <example>L4D2 Brasil | Competitive #1</example>
    public required string Name { get; init; }

    /// <summary>Description written by the administration, such as the rules or the region of the server. Absent when there is none.</summary>
    public string? Description { get; init; }

    /// <summary>Address to connect to, usually <c>ip:port</c>. Absent when the administration did not set it.</summary>
    /// <example>203.0.113.10:27015</example>
    public string? Address { get; init; }

    /// <summary>Another address of the same server, such as a domain name. Absent when there is none.</summary>
    /// <example>l4d2.example.com:27015</example>
    public string? AlternativeAddress { get; init; }

    /// <summary>Steam link that opens the game and connects to <c>address</c>. Absent when there is no address.</summary>
    /// <example>steam://connect/203.0.113.10:27015</example>
    public string? ConnectUrl { get; init; }

    /// <summary>Connection state of the game server with the site.</summary>
    /// <example>Online</example>
    public required GameServerConnectionState State { get; init; }

    /// <summary>Name of the map being played, as the game knows it. Absent when the server has not reported it.</summary>
    /// <example>c2m1_highway</example>
    public string? Map { get; init; }

    /// <summary>Name of the campaign of the map. Absent when the map is unknown or not reported.</summary>
    /// <example>Dark Carnival</example>
    public string? Campaign { get; init; }

    /// <summary>Name of the game configuration loaded on the server, such as a competitive config. Absent when the server has not reported it.</summary>
    /// <example>ZoneMod</example>
    public string? Configuration { get; init; }

    /// <summary>Number of players in each team in the loaded configuration. Absent when the server has not reported it.</summary>
    /// <example>4</example>
    public int? TeamSize { get; init; }

    /// <summary>Maximum number of players in the server: the value reported by the server or, without it, twice the team size.</summary>
    /// <example>8</example>
    public required int MaxPlayers { get; init; }

    /// <summary>Score of the team playing as survivors, as the scoreboard of the live page shows it. Absent before the first score is reported.</summary>
    /// <example>812</example>
    public int? SurvivorScore { get; init; }

    /// <summary>Score of the team playing as infected, as the scoreboard of the live page shows it. Absent before the first score is reported.</summary>
    /// <example>640</example>
    public int? InfectedScore { get; init; }

    /// <summary>Number of survivors, infected and spectators in the server, as the server lists them. 0 while the server does not answer.</summary>
    /// <example>8</example>
    public required int Players { get; init; }
}
