namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// Identification of a team of a championship.
/// </summary>
public class ChampionshipTeamReferenceResult
{
    /// <summary>Identifier of the team, unique across every championship.</summary>
    /// <example>42</example>
    public required int Id { get; init; }

    /// <summary>Name of the team.</summary>
    /// <example>Midnight Riders</example>
    public required string Name { get; init; }

    /// <summary>Short tag of the team. Absent when the team has none or when it is not known in the list it comes from.</summary>
    /// <example>MR</example>
    public string? Tag { get; init; }

    /// <summary>Address of the flag (image) of the team, relative to the site. The <c>v</c> query value changes when the flag changes. Absent when the team has no flag.</summary>
    /// <example>/championship-flags/42?v=3f9a1c2e</example>
    public string? FlagUrl { get; init; }
}
