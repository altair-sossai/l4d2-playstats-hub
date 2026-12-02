using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;

public static class PlayerSorting
{
    public static readonly IReadOnlyList<PlayerResultProperty> SummaryColumns =
    [
        PlayerResultProperty.Wins,
        PlayerResultProperty.Loss,
        PlayerResultProperty.Games,
        PlayerResultProperty.MvpSiDamage,
        PlayerResultProperty.MvpCommon,
        PlayerResultProperty.TankWipes,
        PlayerResultProperty.WinRate,
        PlayerResultProperty.RageQuit
    ];

    public static decimal Value(RankingPlayer player, PlayerResultProperty property)
    {
        return property switch
        {
            PlayerResultProperty.Experience => player.Experience,
            PlayerResultProperty.Games => player.Games,
            PlayerResultProperty.Wins => player.Wins,
            PlayerResultProperty.Loss => player.Loss,
            PlayerResultProperty.WinRate => player.WinRate,
            PlayerResultProperty.RageQuit => player.RageQuit,
            PlayerResultProperty.MvpSiDamage => player.MvpSiDamage,
            PlayerResultProperty.MvpCommon => player.MvpCommon,
            PlayerResultProperty.LvpFfGiven => player.LvpFfGiven,
            PlayerResultProperty.TankWipes => player.TankWipes,
            PlayerResultProperty.Died => player.Died,
            PlayerResultProperty.Incaps => player.Incaps,
            PlayerResultProperty.DmgTaken => player.DmgTaken,
            PlayerResultProperty.Common => player.Common,
            PlayerResultProperty.SiKilled => player.SiKilled,
            PlayerResultProperty.SiDamage => player.SiDamage,
            PlayerResultProperty.TankDamage => player.TankDamage,
            PlayerResultProperty.RockEats => player.RockEats,
            PlayerResultProperty.Skeets => player.Skeets,
            PlayerResultProperty.SkeetsMelee => player.SkeetsMelee,
            PlayerResultProperty.Levels => player.Levels,
            PlayerResultProperty.Crowns => player.Crowns,
            PlayerResultProperty.FfGiven => player.FfGiven,
            PlayerResultProperty.DmgTotal => player.DmgTotal,
            PlayerResultProperty.DmgTank => player.DmgTank,
            PlayerResultProperty.DmgSpit => player.DmgSpit,
            PlayerResultProperty.HunterDpDmg => player.HunterDpDmg,
            _ => 0
        };
    }


    public static List<RankingPlayer> Sort(IEnumerable<RankingPlayer> players, PlayerResultProperty? property, bool asc)
    {
        if (property == null)
            return Ranked(players, asc);

        var rows = players.Select(player => (Player: player, Value: Value(player, property.Value)));

        return asc
            ? [.. rows.OrderBy(row => row.Value).ThenBy(row => row.Player.CommunityId).Select(row => row.Player)]
            : [.. rows.OrderByDescending(row => row.Value).ThenByDescending(row => row.Player.CommunityId).Select(row => row.Player)];
    }

    private static List<RankingPlayer> Ranked(IEnumerable<RankingPlayer> players, bool asc)
    {
        return asc
            ? [.. players.OrderByDescending(player => player.Position).ThenBy(player => player.CommunityId)]
            : [.. players.OrderBy(player => player.Position).ThenBy(player => player.CommunityId)];
    }
}
