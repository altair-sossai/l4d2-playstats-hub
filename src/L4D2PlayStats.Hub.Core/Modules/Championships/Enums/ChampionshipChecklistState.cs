namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// Who has to act on a step of the checklist of a captain.
/// </summary>
public enum ChampionshipChecklistState
{
    /// <summary>The step is done.</summary>
    Done,

    /// <summary>The team of the captain has to act.</summary>
    Ours,

    /// <summary>The other team has to act.</summary>
    Theirs,

    /// <summary>The administration of the site has to act.</summary>
    Administration,

    /// <summary>The step waits for an earlier step.</summary>
    Locked,

    /// <summary>The team may do it, but nothing waits for it.</summary>
    Optional,

    /// <summary>The step happens later by itself, such as the games on the server.</summary>
    Upcoming
}
