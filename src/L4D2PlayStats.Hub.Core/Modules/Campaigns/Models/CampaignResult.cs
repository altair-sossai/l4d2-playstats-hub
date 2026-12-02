namespace L4D2PlayStats.Hub.Core.Modules.Campaigns.Models;

/// <summary>
/// A campaign the site knows, with its maps in order. The site uses it to name the campaign of a map and to group the matches.
/// </summary>
public class CampaignResult
{
    /// <summary>Name of the campaign.</summary>
    /// <example>Dark Carnival</example>
    public required string Name { get; init; }

    /// <summary>Names of the maps of the campaign, as the game knows them, from the first to the last.</summary>
    public required IReadOnlyList<string> Maps { get; init; }

    /// <summary>Address of the picture of the campaign, relative to the site (JPEG). A placeholder picture when the site has none for the campaign.</summary>
    /// <example>/imgs/campaigns/dark-carnival.jpg</example>
    public required string ImageUrl { get; init; }
}
