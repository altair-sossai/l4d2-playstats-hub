using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;

namespace L4D2PlayStats.Hub.Web.Models.Matches;

// The buttons of the administrators on the page of a match (its links and Delete, for the whole match) and of a map (Delete, for the map or the match).
public record MatchDeleteModel(MatchResult Match, string Campaign, DateTime Start, int MapCount, MatchStatisticsResult? Map, ChampionshipMatchLink? Championship)
{
    public string? MapName => Map?.Statistic?.GameRound?.MapName;
}
