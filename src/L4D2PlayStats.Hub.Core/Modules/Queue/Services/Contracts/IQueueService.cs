using L4D2PlayStats.Hub.Core.Modules.Queue.Enums;
using L4D2PlayStats.Hub.Core.Modules.Queue.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Core.Modules.Queue.Services.Contracts;

public interface IQueueService
{
    Task<QueueState> StateAsync(GameServer server, CancellationToken cancellationToken = default);
    Task<QueueState> ConnectAsync(GameServer server, IReadOnlyList<long> players, int timeoutSeconds, CancellationToken cancellationToken = default);
    Task<QueueState> DisconnectAsync(GameServer server, long player, int timeoutSeconds, CancellationToken cancellationToken = default);
    Task<QueueState> StartGameAsync(GameServer server, IReadOnlyList<long> teamA, IReadOnlyList<long> teamB, CancellationToken cancellationToken = default);
    Task<QueueState> WinnerAsync(GameServer server, QueueTeam? winningTeam, CancellationToken cancellationToken = default);
    Task<QueueState> ReorganizeAsync(GameServer server, IReadOnlyList<long> winners, IReadOnlyList<long> losers, int timeoutSeconds, CancellationToken cancellationToken = default);
}
