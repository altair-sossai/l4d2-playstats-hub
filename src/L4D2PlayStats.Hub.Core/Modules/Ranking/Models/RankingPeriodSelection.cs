using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Seasons;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

public record RankingPeriodSelection
{
    public Season? Season { get; init; }
    public int? Year { get; init; }
    public bool AllTime { get; init; }
    public required Season CurrentSeason { get; init; }
    public required IReadOnlyList<Season> Seasons { get; init; }
    public required IReadOnlyList<RankingPeriodOption> Options { get; init; }
    public RankingPeriodKind Kind => AllTime ? RankingPeriodKind.AllTime : Year != null ? RankingPeriodKind.Year : RankingPeriodKind.Season;
    public bool IsCurrent => Season != null && Season.Id == CurrentSeason.Id;
}
