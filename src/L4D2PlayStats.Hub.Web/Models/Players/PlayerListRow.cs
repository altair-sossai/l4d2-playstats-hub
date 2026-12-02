using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public class PlayerListRow(RankingPlayer player, PlayerResultProperty property)
{
    public RankingPlayer Player => player;
    public long CommunityId => player.CommunityId;
    public string Name => player.MainName;
    public decimal Value { get; } = PlayerSorting.Value(player, property);
    public int Games => player.Games;
    public decimal? PerGame => Games > 0 ? Value / Games : null;
}
