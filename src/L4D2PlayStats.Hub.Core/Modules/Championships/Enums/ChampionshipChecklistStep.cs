namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// A step of the checklist that the captain area shows to the captain and the vice-captain of a team.
/// </summary>
public enum ChampionshipChecklistStep
{
    /// <summary>The team picks its players in the draft.</summary>
    Draft,

    /// <summary>The name, tag and flag of the team, sent for approval.</summary>
    Identity,

    /// <summary>The captain chooses the vice-captain.</summary>
    ViceCaptain,

    /// <summary>Both teams agree on the date of a series.</summary>
    Date,

    /// <summary>The team vetoes a campaign of a series.</summary>
    Veto,

    /// <summary>The other team vetoes a campaign of a series.</summary>
    OpponentVeto,

    /// <summary>One team chooses the campaign of a game of a series.</summary>
    Pick,

    /// <summary>The deciding game, whose campaign is drawn only when it is needed.</summary>
    Decider,

    /// <summary>The administration chooses or draws the campaigns of a series.</summary>
    Campaigns,

    /// <summary>The teams play the series on the server.</summary>
    Play
}
