namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;

/// <summary>
/// The result of a match for a player.
/// </summary>
public enum MatchOutcome
{
    /// <summary>The team of the player won the match.</summary>
    Win,

    /// <summary>The team of the player lost the match.</summary>
    Loss,

    /// <summary>Both teams ended the match with the same score.</summary>
    Draw,

    /// <summary>The player was on the first map and not on the last one. It counts as a loss.</summary>
    RageQuit
}
