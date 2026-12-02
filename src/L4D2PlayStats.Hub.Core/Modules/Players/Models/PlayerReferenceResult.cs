namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Identification of a player.
/// </summary>
public class PlayerReferenceResult
{
    /// <summary>SteamID64 of the player, as a string because it does not fit in a JavaScript number. It is the id used in the addresses of the API and of the site.</summary>
    /// <example>76561198000000001</example>
    public required string CommunityId { get; init; }

    /// <summary>Steam ID in the STEAM_1:X:Y format used by the game servers.</summary>
    /// <example>STEAM_1:1:19867136</example>
    public required string SteamId { get; init; }

    /// <summary>Name shown by the site: the name set by an administrator, or else the name the player used the most.</summary>
    /// <example>Ellis</example>
    public required string Name { get; init; }

    /// <summary>Address of the Steam avatar of the player, relative to the site (JPEG, served by the site).</summary>
    /// <example>/avatar/76561198000000001</example>
    public required string AvatarUrl { get; init; }

    /// <summary>Address of the Steam community profile of the player.</summary>
    /// <example>https://steamcommunity.com/profiles/76561198000000001</example>
    public required string ProfileUrl { get; init; }
}
