namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// Color of the health bar of a survivor, as in the game.
/// </summary>
public enum HealthColor
{
    /// <summary>40 or more permanent health points.</summary>
    Green,

    /// <summary>From 25 to 39 permanent health points.</summary>
    Orange,

    /// <summary>Less than 25 permanent health points, or incapacitated.</summary>
    Red
}
