using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Web.Models.Live;

public class LiveServerViewModel
{
    public ServerCardViewModel Card { get; init; } = null!;
    public IReadOnlyList<ServerCardViewModel> Servers { get; init; } = [];
    public LiveFeedViewModel Feed { get; init; } = null!;
    public bool ChatEnabled { get; init; }
    public bool RemoteCommandsEnabled { get; init; }
    public Ban? ChatBan { get; init; }
    public ChampionshipServerSession? ChampionshipChat { get; init; }
    public bool Administrator { get; init; }
    public string SiteName { get; init; } = null!;
    public string? BroadcastSubscribeUrl { get; init; }
    public bool SingleServer => Servers.Count <= 1;
}
