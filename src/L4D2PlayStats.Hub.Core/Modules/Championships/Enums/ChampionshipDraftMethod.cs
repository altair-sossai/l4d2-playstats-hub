namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// How the participants are split into teams.
/// </summary>
public enum ChampionshipDraftMethod
{
    /// <summary>The administrators put each player in a team.</summary>
    Manual,

    /// <summary>The players are drawn into the teams at random.</summary>
    Roulette,

    /// <summary>The players are split into pots by level and each team gets one player of each pot.</summary>
    Pots,

    /// <summary>The captains take turns choosing players, and the order reverses every round.</summary>
    Snake,

    /// <summary>The captains take turns choosing players, always in the same order.</summary>
    Linear
}
