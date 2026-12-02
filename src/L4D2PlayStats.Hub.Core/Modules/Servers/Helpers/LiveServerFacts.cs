using L4D2PlayStats.Hub.Core.Modules.Campaigns.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;

public static class LiveServerFacts
{
    public static string Name(GameServer server, GameServerStatus status)
    {
        return string.IsNullOrWhiteSpace(status.Signal?.Hostname) ? server.Name : status.Signal.Hostname;
    }

    public static int MaxPlayers(GameServerStatus status, LiveSnapshot snapshot)
    {
        return status.Signal?.MaxPlayers ?? (snapshot.Configuration is { TeamSize: > 0 } configuration ? configuration.TeamSize : AppConsts.DefaultTeamSize) * 2;
    }

    public static string? Campaign(CampaignCatalog catalog, string? map)
    {
        return string.IsNullOrEmpty(map) ? null : catalog.FindUsingMapName(map)?.Name;
    }

    public static string? ConnectUrl(GameServer server)
    {
        return string.IsNullOrEmpty(server.Address) ? null : $"{AppConsts.SteamConnectUrl}{server.Address}";
    }
}
