using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Seasons;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

public class RankingPeriodOption
{
    public Season? Season { get; init; }
    public int? Year { get; init; }
    public bool AllTime { get; init; }
    public RankingPeriodKind Kind => AllTime ? RankingPeriodKind.AllTime : Year != null ? RankingPeriodKind.Year : RankingPeriodKind.Season;
}
