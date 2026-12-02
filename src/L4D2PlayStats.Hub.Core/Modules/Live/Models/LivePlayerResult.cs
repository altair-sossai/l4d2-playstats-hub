using L4D2PlayStats.Hub.Core.Modules.Live.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Models;

/// <summary>
/// A player in a game server, as the live page shows it.
/// </summary>
public class LivePlayerResult
{
    /// <summary>SteamID64 of the player, as a string. Absent for bots and for players the server could not identify.</summary>
    /// <example>76561198000000001</example>
    public string? CommunityId { get; init; }

    /// <summary>Steam ID in the STEAM_1:X:Y format. Absent when <c>communityId</c> is absent.</summary>
    /// <example>STEAM_1:1:19867136</example>
    public string? SteamId { get; init; }

    /// <summary>Name of the player: the name set by an administrator of the site, or else the name in the game. Absent when the server did not send it.</summary>
    /// <example>Ellis</example>
    public string? Name { get; init; }

    /// <summary>Address of the Steam avatar of the player, relative to the site. Absent when <c>communityId</c> is absent.</summary>
    /// <example>/avatar/76561198000000001</example>
    public string? AvatarUrl { get; init; }

    /// <summary>Address of the Steam community profile of the player. Absent when <c>communityId</c> is absent.</summary>
    /// <example>https://steamcommunity.com/profiles/76561198000000001</example>
    public string? ProfileUrl { get; init; }

    /// <summary>True when the player is a bot.</summary>
    /// <example>false</example>
    public required bool IsBot { get; init; }

    /// <summary>True when the player is an administrator of the game server.</summary>
    /// <example>false</example>
    public required bool IsAdmin { get; init; }

    /// <summary>Latency of the player in seconds (0.05 is 50 ms). Absent when the server did not send it.</summary>
    /// <example>0.05</example>
    public decimal? Latency { get; init; }

    /// <summary>Quality of the connection, from <c>latency</c>. Absent when <c>latency</c> is absent.</summary>
    /// <example>Low</example>
    public LatencyType? LatencyType { get; init; }
}
