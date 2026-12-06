using System.Collections.Concurrent;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using Microsoft.AspNetCore.SignalR;

namespace L4D2PlayStats.Hub.Web.Infrastructure.Live;

public class DraftNotifier(IHubContext<LiveHub> hubContext, DraftWatchers watchers, IServiceScopeFactory scopeFactory)
{
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private readonly ConcurrentDictionary<int, int> _stamps = new();

    public async Task NotifyAsync(CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            var watched = watchers.Championships;

            foreach (var championshipId in _stamps.Keys.Where(championshipId => !watched.Contains(championshipId)))
                _stamps.TryRemove(championshipId, out _);

            if (watched.Count == 0)
                return;

            using var scope = scopeFactory.CreateScope();
            var log = scope.ServiceProvider.GetRequiredService<IChampionshipLogService>();

            foreach (var championshipId in watched)
            {
                var stamp = await log.LatestAsync(championshipId, cancellationToken);

                var tracked = _stamps.TryGetValue(championshipId, out var previous);

                _stamps[championshipId] = stamp;

                if (tracked && previous != stamp)
                    await hubContext.Clients.Group(DraftWatchers.Group(championshipId)).SendAsync(AppConsts.DraftHubChangedMethod, stamp, cancellationToken);
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public void Track(int championshipId, int stamp)
    {
        _stamps.TryAdd(championshipId, stamp);
    }
}
