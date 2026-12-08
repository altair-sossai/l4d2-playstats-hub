using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Queue.Enums;
using L4D2PlayStats.Hub.Core.Modules.Queue.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Queue.Models;
using L4D2PlayStats.Hub.Core.Modules.Queue.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Queue.Services;

public class QueueService(HubDbContext dbContext, QueueLock queueLock, IClock clock) : IQueueService
{
    public Task<QueueState> StateAsync(GameServer server, CancellationToken cancellationToken = default)
    {
        return RunAsync(server, (_, _) => Task.CompletedTask, cancellationToken);
    }

    public Task<QueueState> ConnectAsync(GameServer server, IReadOnlyList<long> players, int timeoutSeconds, CancellationToken cancellationToken = default)
    {
        var timeout = Timeout(timeoutSeconds);

        return RunAsync(server, (entries, now) =>
        {
            foreach (var player in players.Distinct().Take(AppConsts.QueueMaxPlayers))
                Connect(entries, server, player, timeout, now);

            return Task.CompletedTask;
        }, cancellationToken);
    }

    public Task<QueueState> DisconnectAsync(GameServer server, long player, int timeoutSeconds, CancellationToken cancellationToken = default)
    {
        var timeout = Timeout(timeoutSeconds);

        return RunAsync(server, (entries, now) =>
        {
            var entry = entries.Find(e => e.CommunityId == player);

            if (entry != null && entry.GameServerId == server.Id && entry.ExpiresAtUtc == null)
            {
                entry.ExpiresAtUtc = now.AddSeconds(timeout);
                entry.TimeoutSeconds = timeout;
            }

            return Task.CompletedTask;
        }, cancellationToken);
    }

    public Task<QueueState> StartGameAsync(GameServer server, IReadOnlyList<long> teamA, IReadOnlyList<long> teamB, CancellationToken cancellationToken = default)
    {
        return RunAsync(server, async (_, now) =>
        {
            var starters = await StartersAsync(server, cancellationToken);

            dbContext.QueueStarters.RemoveRange(starters);
            await dbContext.SaveChangesAsync(cancellationToken);

            var first = teamA.Distinct().Take(AppConsts.QueueMaxPlayers).ToList();
            var second = teamB.Distinct().Except(first).Take(AppConsts.QueueMaxPlayers).ToList();

            foreach (var player in first)
                dbContext.QueueStarters.Add(new QueueStarter { GameServerId = server.Id, CommunityId = player, Team = QueueTeam.A });

            foreach (var player in second)
                dbContext.QueueStarters.Add(new QueueStarter { GameServerId = server.Id, CommunityId = player, Team = QueueTeam.B });

            var game = await GameAsync(server, now, cancellationToken);
            game.WinningTeam = null;
        }, cancellationToken);
    }

    public Task<QueueState> WinnerAsync(GameServer server, QueueTeam? winningTeam, CancellationToken cancellationToken = default)
    {
        return RunAsync(server, async (_, now) =>
        {
            var game = await GameAsync(server, now, cancellationToken);
            game.WinningTeam = winningTeam;
        }, cancellationToken);
    }

    public Task<QueueState> ReorganizeAsync(GameServer server, IReadOnlyList<long> winners, IReadOnlyList<long> losers, int timeoutSeconds, CancellationToken cancellationToken = default)
    {
        var timeout = Timeout(timeoutSeconds);
        var front = winners.Distinct().Take(AppConsts.QueueMaxPlayers).ToList();
        var back = losers.Distinct().Except(front).Take(AppConsts.QueueMaxPlayers).ToList();

        return RunAsync(server, async (entries, now) =>
        {
            var game = await dbContext.QueueGames.FindAsync([server.Id], cancellationToken);
            var starters = await StartersAsync(server, cancellationToken);
            var moved = entries.Where(e => front.Contains(e.CommunityId) || back.Contains(e.CommunityId)).ToDictionary(e => e.CommunityId);

            entries.RemoveAll(e => moved.ContainsKey(e.CommunityId));

            for (var i = front.Count - 1; i >= 0; i--)
                entries.Insert(0, Requeue(moved, server, front[i], entries.Count == 0 ? 0 : entries[0].Position - 1, timeout, now));

            foreach (var player in back)
                entries.Add(Requeue(moved, server, player, NextPosition(entries), timeout, now));

            dbContext.QueueStarters.RemoveRange(starters);

            if (game != null)
            {
                game.WinningTeam = null;
                game.UpdatedAtUtc = now;
            }
        }, cancellationToken);
    }

    private async Task<QueueState> RunAsync(GameServer server, Func<List<QueueEntry>, DateTime, Task> change, CancellationToken cancellationToken)
    {
        await queueLock.Semaphore.WaitAsync(cancellationToken);

        try
        {
            var now = clock.UtcNow;
            var entries = await dbContext.QueueEntries.OrderBy(e => e.Position).ToListAsync(cancellationToken);

            var expired = entries.Where(e => e.IsExpired(now)).ToList();

            if (expired.Count > 0)
            {
                dbContext.QueueEntries.RemoveRange(expired);
                entries.RemoveAll(expired.Contains);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            await change(entries, now);
            await dbContext.SaveChangesAsync(cancellationToken);

            return await StateAsync(server, entries, now, cancellationToken);
        }
        finally
        {
            queueLock.Semaphore.Release();
        }
    }

    private async Task<QueueState> StateAsync(GameServer server, List<QueueEntry> entries, DateTime now, CancellationToken cancellationToken)
    {
        var players = entries
            .Where(e => e.GameServerId == server.Id && !e.IsExpired(now))
            .OrderBy(e => e.Position)
            .Select(e => new QueueStateEntry(e.CommunityId, e.ExpiresIn(now)))
            .ToList();

        var game = await dbContext.QueueGames.AsNoTracking().FirstOrDefaultAsync(g => g.GameServerId == server.Id, cancellationToken);

        if (game == null || game.UpdatedAtUtc < now - AppConsts.QueueGameMaxAge)
            return new QueueState(players, [], [], null);

        var starters = await StartersAsync(server, cancellationToken);

        return new QueueState(
            players,
            starters.Where(s => s.Team == QueueTeam.A).Select(s => s.CommunityId).ToList(),
            starters.Where(s => s.Team == QueueTeam.B).Select(s => s.CommunityId).ToList(),
            game.WinningTeam);
    }

    private void Connect(List<QueueEntry> entries, GameServer server, long player, int timeout, DateTime now)
    {
        var entry = entries.Find(e => e.CommunityId == player);

        if (entry == null)
        {
            entry = new QueueEntry { CommunityId = player, Position = NextPosition(entries) };
            dbContext.QueueEntries.Add(entry);
            entries.Add(entry);
        }

        entry.GameServerId = server.Id;
        entry.SeenAtUtc = now;
        entry.ExpiresAtUtc = null;
        entry.TimeoutSeconds = timeout;
    }

    private QueueEntry Requeue(Dictionary<long, QueueEntry> moved, GameServer server, long player, long position, int timeout, DateTime now)
    {
        var connected = moved.TryGetValue(player, out var entry) && entry.IsConnected(now);

        if (entry == null)
        {
            entry = new QueueEntry { CommunityId = player, GameServerId = server.Id, SeenAtUtc = now };
            dbContext.QueueEntries.Add(entry);
        }

        entry.Position = position;

        if (!connected)
        {
            entry.ExpiresAtUtc = now.AddSeconds(timeout);
            entry.TimeoutSeconds = timeout;
        }

        return entry;
    }

    private async Task<QueueGame> GameAsync(GameServer server, DateTime now, CancellationToken cancellationToken)
    {
        var game = await dbContext.QueueGames.FindAsync([server.Id], cancellationToken);

        if (game == null)
        {
            game = new QueueGame { GameServerId = server.Id };
            dbContext.QueueGames.Add(game);
        }

        game.UpdatedAtUtc = now;

        return game;
    }

    private Task<List<QueueStarter>> StartersAsync(GameServer server, CancellationToken cancellationToken)
    {
        return dbContext.QueueStarters.Where(s => s.GameServerId == server.Id).OrderBy(s => s.Id).ToListAsync(cancellationToken);
    }

    private static long NextPosition(List<QueueEntry> entries)
    {
        return entries.Count == 0 ? 0 : entries.Max(e => e.Position) + 1;
    }

    private static int Timeout(int timeoutSeconds)
    {
        return Math.Clamp(timeoutSeconds, 0, AppConsts.QueueMaxTimeoutSeconds);
    }
}
