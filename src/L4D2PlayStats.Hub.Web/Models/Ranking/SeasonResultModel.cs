using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Seasons;

namespace L4D2PlayStats.Hub.Web.Models.Ranking;

public class SeasonResultModel
{
    public required Season Season { get; init; }
    public required IReadOnlyList<RankingPlayer> Players { get; init; }
    public required IReadOnlyList<SeasonHighlight> Highlights { get; init; }
    public int Matches { get; init; }
    public int HighlightMinimumGames { get; init; }
    public RankingPeriod Period => RankingPeriod.ForSeason(Season);
    public RankingPlayer Champion => Players[0];
}
