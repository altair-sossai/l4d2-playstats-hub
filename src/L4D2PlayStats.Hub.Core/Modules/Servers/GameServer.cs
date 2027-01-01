using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Servers;

public class GameServer
{
    public int Id { get; set; }
    public string PublicId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
    public string? AlternativeAddress { get; set; }
    public string? Description { get; set; }
    public long? BroadcastCommunityId { get; set; }
    public int? BroadcastDelayInSeconds { get; set; }
    public bool BroadcastEnabled { get; set; }
    public string? BroadcastTitle { get; set; }
    public BroadcastPrivacy BroadcastPrivacy { get; set; }
    public int? BroadcastMinimumPlayers { get; set; }
    public int? BroadcastStartAfterSeconds { get; set; }
    public int? BroadcastStopAfterSeconds { get; set; }
    public int? BroadcastMaximumPerMatch { get; set; }
    public BroadcastVideoQuality? BroadcastVideoQuality { get; set; }
    public BroadcastFramesPerSecond? BroadcastFramesPerSecond { get; set; }
    public int? BroadcastVideoBitrateInKbps { get; set; }
    public string? BroadcastKeyHash { get; set; }
    public string KeyHash { get; set; } = null!;
    public bool Enabled { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? LastSeenAtUtc { get; set; }

    public int EffectiveBroadcastDelayInSeconds => BroadcastDelayInSeconds ?? AppConsts.GameServerBroadcastDefaultDelayInSeconds;
}
