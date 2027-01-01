using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Models;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Broadcasts.Services;

public class BroadcastService(HubDbContext dbContext, HubState hubState, IClock clock) : IBroadcastService
{
    public async Task RecordAsync(GameServer server, string videoId, BroadcastPosition position, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var broadcast = await dbContext.Broadcasts
                .Include(item => item.Marks)
                .FirstOrDefaultAsync(item => item.GameServerId == server.Id && item.VideoId == videoId, cancellationToken);

            if (broadcast == null)
            {
                broadcast = new Broadcast
                {
                    GameServerId = server.Id,
                    ServerName = server.Name,
                    VideoId = videoId,
                    CreatedAtUtc = clock.UtcNow
                };

                dbContext.Broadcasts.Add(broadcast);
            }

            // The video shows the game late, so it does not have the last seconds yet.
            broadcast.RecordedUntilUtc = clock.UtcNow.AddSeconds(-server.EffectiveBroadcastDelayInSeconds);

            var mark = broadcast.Marks.FirstOrDefault(item => IsClose((position.CapturedAtUtc - item.CapturedAtUtc).TotalSeconds));

            // The program repeats the same mark at every report while the stream stays open. A stream that fails and opens again
            // sends the same images later, so the last position is the one that counts.
            if (mark == null)
            {
                // A mark is new only when the stream opens again: past the limit it is not a broadcast any more.
                if (broadcast.Marks.Count < AppConsts.BroadcastMaxMarks)
                    broadcast.Marks.Add(new BroadcastMark
                    {
                        CapturedAtUtc = position.CapturedAtUtc,
                        PositionInSeconds = position.PositionInSeconds
                    });
            }
            else if (!IsClose(position.PositionInSeconds - mark.PositionInSeconds))
                mark.PositionInSeconds = position.PositionInSeconds;

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private static bool IsClose(double seconds)
    {
        return Math.Abs(seconds) <= AppConsts.BroadcastMarkToleranceInSeconds;
    }
}
