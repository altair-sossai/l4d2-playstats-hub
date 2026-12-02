namespace L4D2PlayStats.Hub.Core.Modules.Live.Enums;

/// <summary>
/// Where a chat message comes from.
/// </summary>
public enum LiveTeam
{
    /// <summary>A spectator in the game server.</summary>
    Spectator = 1,

    /// <summary>A player of the survivor team.</summary>
    Survivor = 2,

    /// <summary>A player of the infected team.</summary>
    Infected = 3,

    /// <summary>A visitor of the site, through the chat of the live page.</summary>
    External = 4
}
