using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Core.Modules.Broadcasts.Services.Contracts;

public interface IBroadcastService
{
    Task RecordAsync(GameServer server, string videoId, BroadcastPosition position, CancellationToken cancellationToken = default);
}
