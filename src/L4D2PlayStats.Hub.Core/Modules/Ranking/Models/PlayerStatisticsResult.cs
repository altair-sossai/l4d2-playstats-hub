namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

/// <summary>
/// Totals of a player in the period. Every count adds up the matches that count for the ranking.
/// </summary>
public class PlayerStatisticsResult
{
    /// <summary>Matches that ended in a win or a loss for the player. Draws are not counted.</summary>
    public required int Games { get; init; }

    /// <summary>Matches won.</summary>
    public required int Wins { get; init; }

    /// <summary>Matches lost, including the matches the player left before the end (<c>rageQuits</c>).</summary>
    public required int Losses { get; init; }

    /// <summary>Matches that ended with both teams on the same score.</summary>
    public required int Draws { get; init; }

    /// <summary>Wins divided by games, from 0 to 1. 0 when the player has no games.</summary>
    /// <example>0.58</example>
    public required decimal WinRate { get; init; }

    /// <summary>Matches the player left before the end. Each one also counts as a loss.</summary>
    public required int RageQuits { get; init; }

    /// <summary>Longest run of consecutive wins in the period.</summary>
    public required int LongestWinStreak { get; init; }

    /// <summary>Longest run of consecutive losses in the period.</summary>
    public required int LongestLossStreak { get; init; }

    /// <summary>Experience points removed by the administrators as punishments dated inside the period (season, year or all time). Revoked punishments are not counted.</summary>
    public required int Punishment { get; init; }

    /// <summary>MVP awards for dealing the most damage to special infected (SI) in a map. Each one adds experience.</summary>
    public required int MvpSiDamage { get; init; }

    /// <summary>MVP awards for killing the most common infected (CI) in a map. Each one adds experience.</summary>
    public required int MvpCommon { get; init; }

    /// <summary>LVP awards, given to the survivor who dealt the most friendly fire in a map.</summary>
    public required int LvpFfGiven { get; init; }

    /// <summary>Round halves in which the player, as Tank, took down all the survivors and was still alive when the round ended. Each one adds experience.</summary>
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

    /// <summary>Tank rocks that hit the player as survivor.</summary>
    public required int RockEats { get; init; }

    /// <summary>Damage dealt to Witches as survivor.</summary>
    public required int WitchDamage { get; init; }

    /// <summary>Skeets: pouncing Hunters killed in the air, with any weapon.</summary>
    public required int Skeets { get; init; }

    /// <summary>Skeets done with a melee weapon.</summary>
    public required int SkeetsMelee { get; init; }

    /// <summary>Levels: charging Chargers killed with a melee weapon.</summary>
    public required int Levels { get; init; }

    /// <summary>Crowns: Witches killed quickly at close range before they could attack.</summary>
    public required int Crowns { get; init; }

    /// <summary>Friendly fire dealt to survivors who were not incapacitated.</summary>
    public required int FfGiven { get; init; }

    /// <summary>Damage dealt as special infected, including to incapacitated survivors and after a Boomer vomit. Tank damage is excluded.</summary>
    public required int DmgTotal { get; init; }

    /// <summary>Damage dealt as Tank to survivors who were not incapacitated.</summary>
    public required int DmgTank { get; init; }

    /// <summary>Spitter acid damage dealt to survivors who were not incapacitated.</summary>
    public required int DmgSpit { get; init; }

    /// <summary>Sum of the damage of every recorded high pounce as Hunter.</summary>
    public required int HunterDpDmg { get; init; }
}
