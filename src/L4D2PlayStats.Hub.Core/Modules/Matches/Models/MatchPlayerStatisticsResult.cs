namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

/// <summary>
/// Statistics of a player, or the totals of a team, added up over every map of a match. Divide the value of a player by the total of the team for the team share the site shows.
/// </summary>
public class MatchPlayerStatisticsResult
{
    /// <summary>MVP awards for dealing the most damage to special infected (SI) in a round half.</summary>
    public required int MvpSiDamage { get; init; }

    /// <summary>MVP awards for killing the most common infected (CI) in a round half.</summary>
    public required int MvpCommon { get; init; }

    /// <summary>LVP awards, given to the survivor who dealt the most friendly fire in a round half.</summary>
    public required int LvpFfGiven { get; init; }

    /// <summary>Round halves in which the player, as Tank, took down all the survivors and was still alive when the round ended.</summary>
    public required int TankWipes { get; init; }

    /// <summary>Deaths as survivor.</summary>
    public required int Died { get; init; }

    /// <summary>Times incapacitated as survivor.</summary>
    public required int Incaps { get; init; }

    /// <summary>Damage taken as survivor from special infected and from commons attributed to a Boomer. Regular common damage is excluded.</summary>
    public required int DmgTaken { get; init; }

    /// <summary>Common infected killed as survivor.</summary>
    public required int Common { get; init; }

    /// <summary>Special infected killed as survivor.</summary>
    public required int SiKilled { get; init; }

    /// <summary>Damage dealt to special infected as survivor.</summary>
    public required int SiDamage { get; init; }

    /// <summary>Damage dealt to the Tank as survivor.</summary>
    public required int TankDamage { get; init; }

    /// <summary>Damage dealt to the Witch as survivor.</summary>
    public required int WitchDamage { get; init; }

    /// <summary>Tank rocks that hit the player as survivor.</summary>
    public required int RockEats { get; init; }

    /// <summary>Hunters killed in mid-pounce, with full damage, hurt or with a melee weapon.</summary>
    public required int Skeets { get; init; }

    /// <summary>Hunters killed in mid-pounce with a melee weapon. They are also counted in <c>skeets</c>.</summary>
    public required int SkeetsMelee { get; init; }

    /// <summary>Chargers killed in mid-charge with a melee weapon, hurt or not.</summary>
    public required int Levels { get; init; }

    /// <summary>Witches killed before they could attack (crowns), hurt or not.</summary>
    public required int Crowns { get; init; }

    /// <summary>Friendly fire damage dealt to teammates who were not incapacitated.</summary>
    public required int FfGiven { get; init; }

    /// <summary>Damage dealt to survivors as special infected, including incapacitated survivors and common damage after a Boomer bile. Damage as Tank is excluded.</summary>
    public required int DmgTotal { get; init; }

    /// <summary>Damage dealt as Tank to survivors who were not incapacitated.</summary>
    public required int DmgTank { get; init; }

    /// <summary>Damage dealt by Spitter acid to survivors who were not incapacitated.</summary>
    public required int DmgSpit { get; init; }

    /// <summary>Damage of every high pounce as Hunter, added up.</summary>
    public required int HunterDpDmg { get; init; }
}
