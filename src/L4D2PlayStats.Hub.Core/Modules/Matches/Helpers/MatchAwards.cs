using ParsedHalf = L4D2PlayStats.Statistics.Half;
using SurvivorStatistics = L4D2PlayStats.Player;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class MatchAwards
{
    public static List<SurvivorStatistics> Survivors(ParsedHalf half)
    {
        var mvpSiDamage = half.MvpSiDamage;
        var mvpCommon = half.MvpCommon;
        var lvpFfGiven = half.LvpFfGiven;

        return
        [
            .. half.Players
                .OrderByDescending(player => player == mvpSiDamage)
                .ThenByDescending(player => player == mvpCommon)
                .ThenBy(player => player == lvpFfGiven)
        ];
    }
}
