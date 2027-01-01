using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Web.Models.Ranking;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class SeasonHighlights
{
    private static readonly IReadOnlyList<SeasonHighlightColumn> Columns =
    [
        new(SeasonHighlightStatistic.MvpSiDamage, "SI MVP", "times", player => player.MvpSiDamage),
        new(SeasonHighlightStatistic.MvpCommon, "CI MVP", "times", player => player.MvpCommon),
        new(SeasonHighlightStatistic.TankDamage, "Damage to Tank", "per game", player => player.TankDamage, true),
        new(SeasonHighlightStatistic.TankWipes, "Tank wipes", "in total", player => player.TankWipes),
        new(SeasonHighlightStatistic.Skeets, "Skeets", "in total", player => player.Skeets),
        new(SeasonHighlightStatistic.SiDamage, "Damage to SI", "per game", player => player.SiDamage, true),
        new(SeasonHighlightStatistic.InfectedDamage, "Damage as infected", "per game", player => player.DmgTotal, true),
        new(SeasonHighlightStatistic.WinStreak, "Longest win streak", "in a row", player => player.MaxWinStreak)
    ];

    public static List<SeasonHighlight> Of(IReadOnlyList<RankingPlayer> players, int minimumGames)
    {
        return Columns
            .Select(column => new SeasonHighlight(column, players
                .Where(player => column.Total(player) > 0)
                .Where(player => !column.PerGame || player.Games >= minimumGames)
                .OrderByDescending(column.Value)
                .ThenBy(player => player.Games)
                .ThenBy(player => player.Position)
                .Take(AppConsts.SeasonHighlightLeaders)
                .ToList()))
            .Where(highlight => highlight.Leaders.Count > 0)
            .ToList();
    }

    public static int? Place(IReadOnlyList<SeasonHighlight> highlights, SeasonHighlightStatistic statistic, RankingPlayer player)
    {
        var highlight = highlights.FirstOrDefault(highlight => highlight.Column.Statistic == statistic);
        var leaders = highlight?.Leaders.ToList();
        var index = leaders?.IndexOf(player) ?? -1;

        return index < 0 ? null : index + 1;
    }
}
