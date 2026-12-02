namespace L4D2PlayStats.Hub.Core.Modules.Skins.Models;

/// <summary>
/// The skin shop: the skins on sale and the season they last for.
/// </summary>
public class SkinCatalogResult
{
    /// <summary>The current season.</summary>
    public required SkinSeasonResult Season { get; init; }

    /// <summary>Every skin on sale, as the shop groups them: the rarest first, then the most expensive, then by weapon and name.</summary>
    public required IReadOnlyList<SkinResult> Skins { get; init; }
}
