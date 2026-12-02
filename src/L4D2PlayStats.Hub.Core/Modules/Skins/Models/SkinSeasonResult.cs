namespace L4D2PlayStats.Hub.Core.Modules.Skins.Models;

/// <summary>
/// The ranking season the skins are sold in. A bought skin lasts until the end of the season, when the site may refund its stars.
/// </summary>
public class SkinSeasonResult
{
    /// <summary>When the current season ends, in UTC.</summary>
    public required DateTime EndsAt { get; init; }

    /// <summary>Last day of the current season, in the calendar of the time zone of the site.</summary>
    /// <example>2026-12-31</example>
    public required DateOnly LastDay { get; init; }

    /// <summary>Whole days left until the end of the season, 0 on its last day.</summary>
    /// <example>29</example>
    public required int DaysLeft { get; init; }

    /// <summary>Length of a season, in months.</summary>
    /// <example>3</example>
    public required int LengthInMonths { get; init; }

    /// <summary>True when the skins bought are refunded at the end of the season, giving the stars back; false when they are kept.</summary>
    /// <example>true</example>
    public required bool RefundsAtSeasonEnd { get; init; }
}
