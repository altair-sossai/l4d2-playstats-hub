namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// The format of a stage of a championship.
/// </summary>
public enum ChampionshipStageType
{
    /// <summary>A league: the teams of each group play each other and are ranked in a standings table by points.</summary>
    RoundRobin,

    /// <summary>A bracket: the winner of each series moves on to the next round until the final.</summary>
    Knockout
}
