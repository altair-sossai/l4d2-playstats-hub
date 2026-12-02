namespace L4D2PlayStats.Hub.Core.Modules.Community.Enums;

/// <summary>
/// The answer of a voter about a pair of players.
/// </summary>
public enum CommunityVoteOutcome
{
    /// <summary>The player on the left plays better.</summary>
    Left = 1,

    /// <summary>The player on the right plays better.</summary>
    Right = 2,

    /// <summary>Both players are at the same level.</summary>
    SameLevel = 3,

    /// <summary>The voter does not know the player on the left. It does not count as a comparison and is never listed.</summary>
    UnknownLeft = 4,

    /// <summary>The voter does not know the player on the right. It does not count as a comparison and is never listed.</summary>
    UnknownRight = 5,

    /// <summary>The voter knows neither player. It does not count as a comparison and is never listed.</summary>
    UnknownBoth = 6,

    /// <summary>The voter does not know one of the players. It does not count as a comparison and is never listed.</summary>
    UnknownOne = 7
}
