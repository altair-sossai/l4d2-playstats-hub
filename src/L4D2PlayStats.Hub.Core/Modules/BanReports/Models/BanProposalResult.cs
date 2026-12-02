using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

/// <summary>
/// The ban put to the vote, or applied, for a ban request.
/// </summary>
public class BanProposalResult
{
    /// <summary>What the ban blocks.</summary>
    public required IReadOnlyList<BanScopes> Scopes { get; init; }

    /// <summary>How long the ban lasts once applied, in minutes. Absent when the ban ends on a fixed date (<c>endsAt</c>) or is permanent.</summary>
    /// <example>10080</example>
    public int? DurationInMinutes { get; init; }

    /// <summary>When the ban ends, in UTC, when the administration chose a fixed date. Absent otherwise.</summary>
    public DateTime? EndsAt { get; init; }

    /// <summary>True when the ban never ends.</summary>
    /// <example>false</example>
    public required bool IsPermanent { get; init; }

    /// <summary>Reason of the ban, as the banned player sees it. Absent when the administration did not write one.</summary>
    /// <example>Team killing</example>
    public string? Reason { get; init; }
}
