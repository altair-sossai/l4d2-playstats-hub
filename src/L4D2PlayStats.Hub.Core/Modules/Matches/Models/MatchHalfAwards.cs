using SurvivorStatistics = L4D2PlayStats.Player;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Models;

public record MatchHalfAwards(SurvivorStatistics? MvpSiDamage, SurvivorStatistics? MvpCommon, SurvivorStatistics? LvpFfGiven);
