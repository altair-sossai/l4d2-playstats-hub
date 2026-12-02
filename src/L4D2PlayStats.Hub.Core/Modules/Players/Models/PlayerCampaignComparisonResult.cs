namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Results of the two compared players in one campaign.
/// </summary>
public class PlayerCampaignComparisonResult
{
    /// <summary>Name of the campaign.</summary>
    /// <example>Dark Carnival</example>
    public required string Name { get; init; }

    /// <summary>Results of the first player. Absent when the first player never played the campaign in the period.</summary>
    public PlayerCampaignResult? First { get; init; }

    /// <summary>Results of the second player. Absent when the second player never played the campaign in the period.</summary>
    public PlayerCampaignResult? Second { get; init; }
}
