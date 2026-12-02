namespace L4D2PlayStats.Hub.Core.Modules.Championships.Enums;

/// <summary>
/// How the campaigns of the games of a stage are chosen.
/// </summary>
public enum ChampionshipCampaignRule
{
    /// <summary>An administrator chooses each campaign.</summary>
    Manual,

    /// <summary>One campaign is drawn for each round and used by every game of the round.</summary>
    RoundDraw,

    /// <summary>The teams take turns picking the campaigns, and the deciding game is drawn when it is needed.</summary>
    Picks
}
