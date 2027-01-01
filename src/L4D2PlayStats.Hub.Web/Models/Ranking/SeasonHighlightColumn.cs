using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Web.Models.Ranking;

public sealed record SeasonHighlightColumn(SeasonHighlightStatistic Statistic, string Title, string Unit, Func<RankingPlayer, int> Total, bool PerGame = false)
{
    public decimal Value(RankingPlayer player)
    {
        var total = Total(player);

        return PerGame ? (decimal)total / player.Games : total;
    }
}
