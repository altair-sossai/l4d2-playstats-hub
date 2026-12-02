using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class PlayerProperties
{
    public static IReadOnlyList<PlayerResultProperty> SummaryColumns => PlayerSorting.SummaryColumns;

    public static decimal Value(RankingPlayer player, PlayerResultProperty property)
    {
        return PlayerSorting.Value(player, property);
    }

    public static string Title(PlayerResultProperty property)
    {
        return property switch
        {
            PlayerResultProperty.Experience => "Experience",
            PlayerResultProperty.Games => "Games",
            PlayerResultProperty.Wins => "Wins",
            PlayerResultProperty.Loss => "Loss",
            PlayerResultProperty.WinRate => "Win rate",
            PlayerResultProperty.RageQuit => "Rage quit",
            PlayerResultProperty.MvpSiDamage => "SI MVP awards",
            PlayerResultProperty.MvpCommon => "CI MVP awards",
            PlayerResultProperty.LvpFfGiven => "FF LVP awards",
            PlayerResultProperty.TankWipes => "Tank wipes",
            PlayerResultProperty.Died => "Deaths",
            PlayerResultProperty.Incaps => "Times incapacitated",
            PlayerResultProperty.DmgTaken => "SI damage taken",
            PlayerResultProperty.Common => "Commons killed",
            PlayerResultProperty.SiKilled => "SI killed",
            PlayerResultProperty.SiDamage => "Damage to SI",
            PlayerResultProperty.TankDamage => "Damage to Tank",
            PlayerResultProperty.RockEats => "Rock hits taken",
            PlayerResultProperty.Skeets => "Total skeets",
            PlayerResultProperty.SkeetsMelee => "Melee skeets",
            PlayerResultProperty.Levels => "Total levels",
            PlayerResultProperty.Crowns => "Total crowns",
            PlayerResultProperty.FfGiven => "FF dealt (non-incap.)",
            PlayerResultProperty.DmgTotal => "SI damage (excl. Tank)",
            PlayerResultProperty.DmgTank => "Damage as Tank (upright)",
            PlayerResultProperty.DmgSpit => "Spit damage (upright)",
            PlayerResultProperty.HunterDpDmg => "Total pounce damage",
            _ => property.ToString()
        };
    }

    public static string? Help(PlayerResultProperty property)
    {
        return property switch
        {
            PlayerResultProperty.DmgTaken => "Damage from player infected and commons attributed to a Boomer; regular common damage is excluded.",
            PlayerResultProperty.DmgTotal => "SI damage, including incapacitated and post-boom damage; Tank damage is excluded.",
            PlayerResultProperty.HunterDpDmg => "Sum of damage from all recorded high pounces.",
            PlayerResultProperty.TankWipes => "Round halves in which the player, as Tank, wiped the survivors and was still alive when the round ended.",
            _ => null
        };
    }

    public static string Format(PlayerResultProperty property, decimal value)
    {
        return property == PlayerResultProperty.WinRate ? value.ToString("P0") : value.ToString("N0");
    }

    public static bool HasPerGame(PlayerResultProperty property)
    {
        return property is not (PlayerResultProperty.Games or PlayerResultProperty.WinRate);
    }
}
