using L4D2PlayStats.Hub.Core.Modules.Live.Models;

namespace L4D2PlayStats.Hub.Web.Models.AntiCheat;

public class AntiCheatLivePlayerResult(LivePlayer player)
{
    public string Name { get; } = string.IsNullOrWhiteSpace(player.Name) ? player.CommunityId ?? string.Empty : player.Name;
}
