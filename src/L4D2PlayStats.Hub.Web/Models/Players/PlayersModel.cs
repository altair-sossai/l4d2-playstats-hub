using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Enums;

namespace L4D2PlayStats.Hub.Web.Models.Players;

public class PlayersModel(Page<PlayerListRow> players, PlayerResultProperty? orderBy, PlayerResultProperty? sort, bool asc, PlayerPeriodModel period)
{
    public Page<PlayerListRow> Players { get; } = players;
    public PlayerResultProperty? OrderBy { get; } = orderBy;
    public PlayerResultProperty? Sort { get; } = sort;
    public bool Asc { get; } = asc;
    public PlayerPeriodModel Period { get; } = period;
    public bool Summary => OrderBy == null;
}
