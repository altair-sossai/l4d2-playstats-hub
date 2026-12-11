using L4D2PlayStats.Hub.Core.Modules.Matches;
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
            _ => Value((MatchPlayerStatistics)player, property)
        };
    }

    public static decimal Value(MatchPlayerStatistics statistics, PlayerResultProperty property)
    {
        return property switch
        {
            PlayerResultProperty.MvpSiDamage => statistics.MvpSiDamage,
            PlayerResultProperty.MvpCommon => statistics.MvpCommon,
            PlayerResultProperty.LvpFfGiven => statistics.LvpFfGiven,
            PlayerResultProperty.TankWipes => statistics.TankWipes,
            PlayerResultProperty.Died => statistics.Died,
            PlayerResultProperty.Incaps => statistics.Incaps,
            PlayerResultProperty.DmgTaken => statistics.DmgTaken,
            PlayerResultProperty.Common => statistics.Common,
            PlayerResultProperty.SiKilled => statistics.SiKilled,
            PlayerResultProperty.SiDamage => statistics.SiDamage,
            PlayerResultProperty.TankDamage => statistics.TankDamage,
            PlayerResultProperty.RockEats => statistics.RockEats,
            PlayerResultProperty.Skeets => statistics.Skeets,
            PlayerResultProperty.SkeetsMelee => statistics.SkeetsMelee,
            PlayerResultProperty.Levels => statistics.Levels,
            PlayerResultProperty.Crowns => statistics.Crowns,
            PlayerResultProperty.FfGiven => statistics.FfGiven,
            PlayerResultProperty.DmgTotal => statistics.DmgTotal,
            PlayerResultProperty.DmgTank => statistics.DmgTank,
            PlayerResultProperty.DmgSpit => statistics.DmgSpit,
            PlayerResultProperty.HunterDpDmg => statistics.HunterDpDmg,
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
