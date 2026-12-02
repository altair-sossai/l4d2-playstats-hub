using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using ParsedHalf = L4D2PlayStats.Statistics.Half;
using SurvivorStatistics = L4D2PlayStats.Player;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;

public static class MatchAwards
{
    public static MatchHalfAwards Of(ParsedHalf half)
    {
        return new MatchHalfAwards(Top(half, player => player.SiDamage), Top(half, player => player.Common), Top(half, player => player.FfGiven));
    }

    public static List<SurvivorStatistics> Survivors(ParsedHalf half, MatchHalfAwards awards)
    {
        return
        [
            .. half.Players
                .OrderByDescending(player => player == awards.MvpSiDamage)
                .ThenByDescending(player => player == awards.MvpCommon)
                .ThenBy(player => player == awards.LvpFfGiven)
        ];
    }

    private static SurvivorStatistics? Top(ParsedHalf half, Func<SurvivorStatistics, int> value)
    {
        return half.Players.Where(player => value(player) > 0).OrderByDescending(value).FirstOrDefault();
    }
}
