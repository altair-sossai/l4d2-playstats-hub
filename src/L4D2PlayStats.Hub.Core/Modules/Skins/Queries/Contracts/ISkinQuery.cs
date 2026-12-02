using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Skins.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Skins.Queries.Contracts;

/// <summary>
/// Reads the skin shop as an anonymous visitor sees it. Shared by the skins page and the public API.
/// </summary>
public interface ISkinQuery
{
    /// <summary>The skins on sale, with their texts in <paramref name="culture"/>, and the current season.</summary>
    Task<SkinCatalogResult> CatalogAsync(CultureInfo culture, CancellationToken cancellationToken = default);

    /// <summary>The current season: when it ends, the days left, its length and whether the skins are refunded at its end.</summary>
    Task<SkinSeasonResult> SeasonAsync(CancellationToken cancellationToken = default);
}
