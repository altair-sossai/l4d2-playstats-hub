using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Models;

public class PlayerDetails
{
    public required RankingPeriodSelection Period { get; init; }
    public required RankingPlayer Player { get; init; }
    public RankingPlayer? Other { get; init; }
    public required IReadOnlyList<RankingPlayer> Ranking { get; init; }
    public required IReadOnlyList<PlayerRelationRow> Relations { get; init; }
    public required IReadOnlyList<PlayerCampaignRow> Campaigns { get; init; }
    public PlayerRelation? HeadToHead { get; init; }
    public required IReadOnlyList<int> RecentMatchIds { get; init; }
    public IReadOnlyList<PlayerConnectionResult>? RelatedPlayers { get; init; }
}
