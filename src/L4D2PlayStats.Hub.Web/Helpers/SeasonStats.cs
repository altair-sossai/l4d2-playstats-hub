using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Web.Models.Ranking;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class SeasonStats
{
    public static IReadOnlyList<SeasonStat> Champion(SeasonResultModel result)
    {
        var champion = result.Champion;
        var highlights = result.Highlights;

        return
        [
            new SeasonStat("Wins", champion.Wins.ToString("N0")),
            new SeasonStat("Loss", champion.Loss.ToString("N0")),
            new SeasonStat("Win rate", champion.WinRate.ToString("P0")),
            new SeasonStat("Wins in a row", champion.MaxWinStreak.ToString("N0"), SeasonHighlights.Place(highlights, SeasonHighlightStatistic.WinStreak, champion)),
            new SeasonStat("SI MVP", champion.MvpSiDamage.ToString("N0"), SeasonHighlights.Place(highlights, SeasonHighlightStatistic.MvpSiDamage, champion)),
            new SeasonStat("CI MVP", champion.MvpCommon.ToString("N0"), SeasonHighlights.Place(highlights, SeasonHighlightStatistic.MvpCommon, champion)),
            new SeasonStat("Skeets", champion.Skeets.ToString("N0"), SeasonHighlights.Place(highlights, SeasonHighlightStatistic.Skeets, champion)),
            new SeasonStat("Tank wipes", champion.TankWipes.ToString("N0"), SeasonHighlights.Place(highlights, SeasonHighlightStatistic.TankWipes, champion))
        ];
    }

    public static IReadOnlyList<SeasonStat> RunnerUp(RankingPlayer player)
    {
        return
        [
            new SeasonStat("Wins", player.Wins.ToString("N0")),
            new SeasonStat("Loss", player.Loss.ToString("N0")),
            new SeasonStat("Win rate", player.WinRate.ToString("P0")),
            new SeasonStat("SI MVP", player.MvpSiDamage.ToString("N0")),
            new SeasonStat("CI MVP", player.MvpCommon.ToString("N0")),
            new SeasonStat("Tank wipes", player.TankWipes.ToString("N0"))
        ];
    }
}
