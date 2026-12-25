using System.Collections.Concurrent;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Services;

public class GameServerPresence(IClock clock, ILiveSettings liveSettings) : IGameServerPresence
{
    private readonly ConcurrentDictionary<int, GameServerBroadcast> _broadcasts = new();
    private readonly ConcurrentDictionary<string, DateTime> _invalidKeys = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<int, DateTime> _lastBroadcastProgram = new();
    private readonly ConcurrentDictionary<int, DateTime> _lastLiveData = new();
    private readonly ConcurrentDictionary<int, DateTime> _lastSaved = new();
    private readonly ConcurrentDictionary<int, DateTime> _lastSeen = new();
    private readonly ConcurrentDictionary<int, DateTime> _lastStatistics = new();
    private readonly ConcurrentDictionary<int, GameServerSignal> _signals = new();

    public bool Signal(int serverId, GameServerSignal signal)
    {
        signal.ReceivedAtUtc = clock.UtcNow;
        _signals[serverId] = signal;

        return Touch(serverId);
    }

    public void Seen(int serverId)
    {
        _lastSeen[serverId] = clock.UtcNow;
    }

    public void InvalidKey(string publicId)
    {
        _invalidKeys[publicId] = clock.UtcNow;
    }

    public void StatisticsReceived(int serverId)
    {
        _lastStatistics[serverId] = clock.UtcNow;
        Seen(serverId);
    }

    public void LiveDataReceived(int serverId)
    {
        _lastLiveData[serverId] = clock.UtcNow;
        Seen(serverId);
    }

    public void BroadcastProgramSeen(int serverId)
    {
        _lastBroadcastProgram[serverId] = clock.UtcNow;
    }

    public void BroadcastOnAir(int serverId, string videoId)
    {
        _broadcasts[serverId] = new GameServerBroadcast
        {
            VideoId = videoId,
            ReceivedAtUtc = clock.UtcNow
        };
    }

    public void BroadcastOffAir(int serverId)
    {
        _broadcasts.TryRemove(serverId, out _);
    }

    public GameServerStatus GetStatus(GameServer server)
    {
        var now = clock.UtcNow;
        var lastSeen = _lastSeen.TryGetValue(server.Id, out var seen) ? seen : server.LastSeenAtUtc;
        var invalidKey = _invalidKeys.TryGetValue(server.PublicId, out var invalid) ? invalid : (DateTime?)null;

        var signal = _signals.GetValueOrDefault(server.Id);

        // The program that broadcasts tells the video again while it is on the air: one it stopped telling about, as when the program closed, is over.
        var onAir = _broadcasts.TryGetValue(server.Id, out var broadcast)
                    && now - broadcast.ReceivedAtUtc <= TimeSpan.FromSeconds(AppConsts.GameServerBroadcastOnAirWindowInSeconds);

        var status = new GameServerStatus
        {
            LastSeenAtUtc = lastSeen,
            Responding = lastSeen != null && now - lastSeen.Value <= TimeSpan.FromSeconds(liveSettings.Current.OnlineWindowInSeconds),
            InvalidKeyAtUtc = invalidKey,
            Signal = signal,
            ServerIdMatches = ServerIdMatches(server, signal),
            LastStatisticsAtUtc = _lastStatistics.TryGetValue(server.Id, out var statistics) ? statistics : null,
            LastLiveDataAtUtc = _lastLiveData.TryGetValue(server.Id, out var liveData) ? liveData : null,
            LastBroadcastProgramAtUtc = _lastBroadcastProgram.TryGetValue(server.Id, out var broadcastProgram) ? broadcastProgram : null,
            BroadcastVideoId = onAir ? broadcast!.VideoId : null
        };

        var recentInvalidKey = invalidKey != null
                               && now - invalidKey.Value <= TimeSpan.FromMinutes(AppConsts.InvalidKeyWindowInMinutes)
                               && (lastSeen == null || invalidKey.Value > lastSeen.Value);

        if (recentInvalidKey)
            status.State = GameServerConnectionState.InvalidKey;
        else if (lastSeen == null)
            status.State = GameServerConnectionState.Waiting;
        else if (status.Responding)
            status.State = GameServerConnectionState.Online;
        else
            status.State = GameServerConnectionState.Offline;

        return status;
    }

    public void Forget(GameServer server)
    {
        _signals.TryRemove(server.Id, out _);
        _lastSeen.TryRemove(server.Id, out _);
        _lastSaved.TryRemove(server.Id, out _);
        _lastStatistics.TryRemove(server.Id, out _);
        _lastLiveData.TryRemove(server.Id, out _);
        _lastBroadcastProgram.TryRemove(server.Id, out _);
        _broadcasts.TryRemove(server.Id, out _);
        _invalidKeys.TryRemove(server.PublicId, out _);
    }

    private static bool? ServerIdMatches(GameServer server, GameServerSignal? signal)
    {
        if (string.IsNullOrWhiteSpace(signal?.ServerId))
            return null;

        return string.Equals(signal.ServerId.Trim(), server.PublicId, StringComparison.Ordinal);
    }

    private bool Touch(int serverId)
    {
        var now = clock.UtcNow;
        _lastSeen[serverId] = now;

        var mustSave = !_lastSaved.TryGetValue(serverId, out var saved)
                       || now - saved >= TimeSpan.FromSeconds(AppConsts.ServerLastSeenSaveIntervalInSeconds);

        if (mustSave)
            _lastSaved[serverId] = now;

        return mustSave;
    }
}
