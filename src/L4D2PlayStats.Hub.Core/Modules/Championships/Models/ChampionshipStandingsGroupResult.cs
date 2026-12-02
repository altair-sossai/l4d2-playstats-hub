namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The standings table of a group of a league stage.
/// </summary>
public class ChampionshipStandingsGroupResult
{
    /// <summary>Name of the group.</summary>
    /// <example>A</example>
    public required string Name { get; init; }

    /// <summary>The teams of the group, from the first position to the last.</summary>
    public required IReadOnlyList<ChampionshipStandingResult> Standings { get; init; }
}
