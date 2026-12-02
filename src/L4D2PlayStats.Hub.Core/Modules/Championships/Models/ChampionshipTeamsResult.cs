namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The teams of a championship with their players, and the participants who are not in a team yet.
/// </summary>
public class ChampionshipTeamsResult
{
    /// <summary>The teams, by seed and then by name. Empty when the teams were not formed yet.</summary>
    public required IReadOnlyList<ChampionshipTeamResult> Teams { get; init; }

    /// <summary>Participants who are not in any team, in the order they were added.</summary>
    public required IReadOnlyList<ChampionshipPlayerResult> PlayersWithoutTeam { get; init; }
}
