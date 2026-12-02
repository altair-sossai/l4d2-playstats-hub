namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

public class RankingBoard
{
    public required RankingPeriodSelection Period { get; init; }
    public required IReadOnlyList<RankingPlayer> Players { get; init; }
    public required int NextResetInDays { get; init; }
}
