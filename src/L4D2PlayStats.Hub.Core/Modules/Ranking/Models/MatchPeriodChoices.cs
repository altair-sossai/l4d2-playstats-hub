using L4D2PlayStats.Hub.Core.Modules.Seasons;

namespace L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

public record MatchPeriodChoices(IReadOnlyList<Season> Seasons, IReadOnlyList<int> Years, bool HasChoices);
