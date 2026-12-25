using L4D2PlayStats.Hub.Core.Modules.Servers.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;

public interface IGameServerPresence
{
    bool Signal(int serverId, GameServerSignal signal);
    void Seen(int serverId);
    void InvalidKey(string publicId);
    void StatisticsReceived(int serverId);
    void LiveDataReceived(int serverId);
    void BroadcastProgramSeen(int serverId);
    void BroadcastOnAir(int serverId, string videoId);
    void BroadcastOffAir(int serverId);
    GameServerStatus GetStatus(GameServer server);
    void Forget(GameServer server);
}
