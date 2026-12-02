using L4D2PlayStats.Hub.Core.Modules.Skins.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Skins.Models;

/// <summary>
/// A weapon skin sold in the shop of the site. Players buy skins with the MVP stars they earn in the matches and use them in the game servers.
/// </summary>
public class SkinResult
{
    /// <summary>Identifier of the skin, used in the game with <c>!skin {id}</c>.</summary>
    /// <example>ak47_neon</example>
    public required string Id { get; init; }

    /// <summary>Name of the skin in the language asked for, or else in English, or else its identifier.</summary>
    /// <example>Neon Rider</example>
    public required string Title { get; init; }

    /// <summary>Description of the skin in the language asked for, or else in English. Absent when there is none.</summary>
    public string? Description { get; init; }

    /// <summary>Name the author gave to the skin on the Steam Workshop. Absent when unknown.</summary>
    public string? OriginalTitle { get; init; }

    /// <summary>Description the author gave to the skin on the Steam Workshop. Absent when unknown.</summary>
    public string? OriginalDescription { get; init; }

    /// <summary>Weapon the skin changes, as the game names it.</summary>
    /// <example>weapon_smg</example>
    public required string Weapon { get; init; }

    /// <summary>Name of the weapon, as the shop shows it.</summary>
    /// <example>SMG</example>
    public required string WeaponName { get; init; }

    /// <summary>Rarity of the skin.</summary>
    /// <example>Epic</example>
    public required SkinRarity Rarity { get; init; }

    /// <summary>Price in MVP stars.</summary>
    /// <example>120</example>
    public required int Price { get; init; }

    /// <summary>Address of the picture of the skin, relative to the site or on the server of the skin files. Absent when there is no picture.</summary>
    public string? ImageUrl { get; init; }

    /// <summary>Addresses of the screenshots of the skin in the game, in order (WebP). Empty when the skin has none.</summary>
    public required IReadOnlyList<string> Screenshots { get; init; }

    /// <summary>Address of the skin on the Steam Workshop. Absent when unknown.</summary>
    public string? WorkshopUrl { get; init; }

    /// <summary>Name of the author of the skin. Absent when unknown.</summary>
    /// <example>Gabe</example>
    public string? AuthorName { get; init; }

    /// <summary>Address of the Steam profile of the author. Absent when unknown.</summary>
    public string? AuthorProfileUrl { get; init; }
}
