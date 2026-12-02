namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;

/// <summary>
/// A statistic of the players that a list of players can be sorted by.
/// </summary>
public enum PlayerResultProperty
{
    /// <summary>Experience (XP) of the player in the period, the value the ranking is ordered by.</summary>
    Experience,

    /// <summary>Matches played that ended in a win or a loss (draws are not counted).</summary>
    Games,

    /// <summary>Matches won.</summary>
    Wins,

    /// <summary>Matches lost.</summary>
    Loss,

    /// <summary>Wins divided by games, from 0 to 1.</summary>
    WinRate,

    /// <summary>Matches the player left before the end.</summary>
    RageQuit,

    /// <summary>MVP awards for the most damage dealt to special infected (SI) in a map.</summary>
    MvpSiDamage,

    /// <summary>MVP awards for the most common infected (CI) killed in a map.</summary>
    MvpCommon,

    /// <summary>LVP awards, given to the survivor who dealt the most friendly fire in a map.</summary>
    LvpFfGiven,

    /// <summary>Round halves in which the player, as Tank, took down all the survivors and was still alive when the round ended.</summary>
    TankWipes,

    /// <summary>Deaths as survivor.</summary>
    Died,

    /// <summary>Times incapacitated as survivor.</summary>
    Incaps,

    /// <summary>Damage taken as survivor from special infected and from commons attributed to a Boomer; regular common damage is excluded.</summary>
    DmgTaken,

    /// <summary>Common infected killed as survivor.</summary>
    Common,

    /// <summary>Special infected killed as survivor.</summary>
    SiKilled,

    /// <summary>Damage dealt to special infected as survivor.</summary>
    SiDamage,

    /// <summary>Damage dealt to the Tank as survivor.</summary>
    TankDamage,

    /// <summary>Tank rocks that hit the player as survivor.</summary>
    RockEats,

    /// <summary>Skeets: pouncing Hunters killed in the air, with any weapon.</summary>
    Skeets,

    /// <summary>Skeets done with a melee weapon.</summary>
    SkeetsMelee,

    /// <summary>Levels: charging Chargers killed with a melee weapon.</summary>
    Levels,

    /// <summary>Crowns: Witches killed quickly at close range before they could attack.</summary>
    Crowns,

    /// <summary>Friendly fire dealt to survivors who were not incapacitated.</summary>
    FfGiven,

    /// <summary>Damage dealt as special infected, including to incapacitated survivors and after a Boomer vomit; Tank damage is excluded.</summary>
    DmgTotal,

    /// <summary>Damage dealt as Tank to survivors who were not incapacitated.</summary>
    DmgTank,

    /// <summary>Spitter acid damage dealt to survivors who were not incapacitated.</summary>
    DmgSpit,

    /// <summary>Sum of the damage of every recorded high pounce as Hunter.</summary>
    HunterDpDmg
}
