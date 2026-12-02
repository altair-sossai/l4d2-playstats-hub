namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The first three places of a finished championship.
/// </summary>
public class ChampionshipPodiumResult
{
    /// <summary>The champion.</summary>
    public required ChampionshipTeamReferenceResult Champion { get; init; }

    /// <summary>The runner-up. Absent when it is not known.</summary>
    public ChampionshipTeamReferenceResult? RunnerUp { get; init; }

    /// <summary>The third place. Absent when there was no third place series or league position.</summary>
    public ChampionshipTeamReferenceResult? Third { get; init; }
}
