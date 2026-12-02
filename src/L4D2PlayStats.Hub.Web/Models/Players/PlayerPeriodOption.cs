using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Seasons;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public class PlayerPeriodOption(RankingPeriodOption option, string? query)
{
    public Season? Season => option.Season;
    public int? Year => option.Year;
    public bool AllTime => option.AllTime;
    public string? Query { get; } = query;
}
