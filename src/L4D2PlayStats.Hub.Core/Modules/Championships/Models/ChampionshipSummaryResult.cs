using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A championship of the community, as listed on the championships page.
/// </summary>
public class ChampionshipSummaryResult
{
    /// <summary>Identifier of the championship.</summary>
    /// <example>3</example>
    public required int Id { get; init; }

    /// <summary>Unique name of the championship in addresses, used by the other championship endpoints.</summary>
    /// <example>summer-cup-2026</example>
    public required string Slug { get; init; }

    /// <summary>Name of the championship.</summary>
    /// <example>Summer Cup 2026</example>
    public required string Name { get; init; }

    /// <summary>Short description of the championship. Absent when there is none.</summary>
    public string? Description { get; init; }

    /// <summary>The phase the championship is in. Drafts are never returned.</summary>
    /// <example>Running</example>
    public required ChampionshipStatus Status { get; init; }

    /// <summary>The day the championship starts, a date without time in the calendar of the site. Absent when it is not set.</summary>
    /// <example>2026-12-01</example>
    public DateOnly? StartsOn { get; init; }

    /// <summary>The day the championship ends, a date without time in the calendar of the site. Absent when it is not set.</summary>
    /// <example>2026-12-20</example>
    public DateOnly? EndsOn { get; init; }

    /// <summary>Number of teams.</summary>
    /// <example>8</example>
    public required int TeamCount { get; init; }

    /// <summary>Number of participants (players registered in the championship).</summary>
    /// <example>32</example>
    public required int ParticipantCount { get; init; }

    /// <summary>The team that won the championship. Present only when the championship is finished and has a champion.</summary>
    public ChampionshipTeamReferenceResult? Champion { get; init; }

    /// <summary>Address of the banner image, relative to the site. Absent when there is none.</summary>
    /// <example>/championships/images/3/banner-5d1e.webp</example>
    public string? BannerUrl { get; init; }

    /// <summary>Address of the logo image, relative to the site. Absent when there is none.</summary>
    /// <example>/championships/images/3/logo-8a2b.png</example>
    public string? LogoUrl { get; init; }

    /// <summary>Address of the championship page on the site, relative to the site.</summary>
    /// <example>/championships/summer-cup-2026</example>
    public required string Url { get; init; }
}
