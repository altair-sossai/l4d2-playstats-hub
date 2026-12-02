namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// The statistics of the teams and of the players of a championship.
/// </summary>
public class ChampionshipStatisticsResult
{
    /// <summary>The teams, by series won, then games won, then point difference.</summary>
    public required IReadOnlyList<ChampionshipTeamStatisticsResult> Teams { get; init; }

    /// <summary>The players who played games linked to matches of the game server, by MVP awards and then by damage to special infected. Empty when no game is linked to a match.</summary>
    public required IReadOnlyList<ChampionshipPlayerStatisticsResult> Players { get; init; }
}
