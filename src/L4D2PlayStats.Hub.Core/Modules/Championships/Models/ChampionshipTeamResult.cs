namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A team of a championship with its players.
/// </summary>
public class ChampionshipTeamResult
{
    /// <summary>Identifier of the team, unique across every championship.</summary>
    /// <example>42</example>
    public required int Id { get; init; }

    /// <summary>Name of the team.</summary>
    /// <example>Midnight Riders</example>
    public required string Name { get; init; }

    /// <summary>Short tag of the team. Absent when the team has none.</summary>
    /// <example>MR</example>
    public string? Tag { get; init; }

    /// <summary>Address of the flag (image) of the team, relative to the site. Absent when the team has no flag.</summary>
    /// <example>/championship-flags/42?v=3f9a1c2e</example>
    public string? FlagUrl { get; init; }

    /// <summary>Seed of the team, starting at 1: the lower, the stronger it was considered when the series were drawn.</summary>
    /// <example>1</example>
    public required int Seed { get; init; }

    /// <summary>The players: the captain first, then the vice-captain, then the others in the order they joined.</summary>
    public required IReadOnlyList<ChampionshipPlayerResult> Players { get; init; }
}
