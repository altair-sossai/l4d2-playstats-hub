using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Web.Models.Championships;

public sealed record ChampionshipHighlight(ChampionshipStatisticColumn Column, IReadOnlyList<ChampionshipPlayerStatistics> Leaders);
