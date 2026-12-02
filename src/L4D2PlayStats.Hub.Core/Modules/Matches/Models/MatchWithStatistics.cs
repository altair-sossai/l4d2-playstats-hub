namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

public record MatchWithStatistics(MatchResult Match, IReadOnlyList<MatchStatisticsResult> Statistics);
