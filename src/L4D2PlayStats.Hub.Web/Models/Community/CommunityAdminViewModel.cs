using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Community.Models;
using L4D2PlayStats.Hub.Core.Modules.Community.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Community;

public class CommunityAdminViewModel
{
    public CommunityRankingSettings Settings { get; init; } = new();
    public required Page<CommunityVoter> Voters { get; init; }
    public int Blocked { get; init; }
    public string Tab { get; init; } = AppConsts.CommunitySettingsTab;
    public int Votes { get; init; }
    public int RatedPlayers { get; init; }
}
