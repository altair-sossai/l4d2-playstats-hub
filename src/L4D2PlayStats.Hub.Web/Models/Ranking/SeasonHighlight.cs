using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Web.Models.Ranking;

public sealed record SeasonHighlight(SeasonHighlightColumn Column, IReadOnlyList<RankingPlayer> Leaders);
