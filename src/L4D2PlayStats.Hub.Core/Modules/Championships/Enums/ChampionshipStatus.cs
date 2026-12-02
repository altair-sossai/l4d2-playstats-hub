namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// The phase a championship is in.
/// </summary>
public enum ChampionshipStatus
{
    /// <summary>Being prepared by the administrators and not published. Never returned by the public API.</summary>
    Draft,

    /// <summary>Published and gathering its participants.</summary>
    Participants,

    /// <summary>The participants are being split into teams.</summary>
    TeamFormation,

    /// <summary>The games are being played.</summary>
    Running,

    /// <summary>Every game was played and the championship is over.</summary>
    Finished,

    /// <summary>The championship was stopped before the end.</summary>
    Cancelled
}
