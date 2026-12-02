namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

/// <summary>
/// Results of a player in one campaign.
/// </summary>
public class PlayerCampaignResult
{
    /// <summary>Name of the campaign.</summary>
    /// <example>Dark Carnival</example>
    public required string Name { get; init; }

    /// <summary>Matches played in the campaign: wins, losses and draws.</summary>
    public required int Games { get; init; }

    /// <summary>Matches won.</summary>
    public required int Wins { get; init; }

    /// <summary>Matches lost, including rage quits.</summary>
    public required int Losses { get; init; }

    /// <summary>Matches that ended with both teams on the same score.</summary>
    public required int Draws { get; init; }

    /// <summary>Matches the player left before the end.</summary>
    public required int RageQuits { get; init; }

    /// <summary>Wins divided by games, from 0 to 1.</summary>
    /// <example>0.5</example>
    public required decimal WinRate { get; init; }
}
