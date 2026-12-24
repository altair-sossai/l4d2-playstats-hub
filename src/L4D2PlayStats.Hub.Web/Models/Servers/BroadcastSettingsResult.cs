using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Models.Servers;

public class BroadcastSettingsResult(GameServer server)
{
    public string Server { get; } = server.PublicId;
    public bool Enabled { get; } = server.BroadcastEnabled;
    public string Title { get; } = server.BroadcastTitle ?? CoreConsts.GameServerBroadcastDefaultTitle;
    public BroadcastPrivacy Privacy { get; } = server.BroadcastPrivacy;
    public int MinimumPlayers { get; } = server.BroadcastMinimumPlayers ?? CoreConsts.GameServerBroadcastDefaultPlayers;
    public int StartAfterSeconds { get; } = server.BroadcastStartAfterSeconds ?? CoreConsts.GameServerBroadcastDefaultStartAfterInSeconds;
    public int StopAfterSeconds { get; } = server.BroadcastStopAfterSeconds ?? CoreConsts.GameServerBroadcastDefaultStopAfterInSeconds;
    public int DelayInSeconds { get; } = server.BroadcastDelayInSeconds ?? CoreConsts.GameServerBroadcastDefaultDelayInSeconds;
}
