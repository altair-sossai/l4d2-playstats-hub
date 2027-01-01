using L4D2PlayStats.Hub.Core.Modules.Broadcasts;

namespace L4D2PlayStats.Hub.Core.Modules.Clips;

public class Clip
{
    public int Id { get; set; }
    public int BroadcastId { get; set; }
    public Broadcast Broadcast { get; set; } = null!;
    public long CommunityId { get; set; }
    public string? Name { get; set; }
    public DateTime MomentAtUtc { get; set; }
    public int SecondsBefore { get; set; }
    public int SecondsAfter { get; set; }
    public string? Description { get; set; }
    public bool Automatic { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime ReadyAtUtc { get; set; }
    public bool Prepared { get; set; }
    public string? Map { get; set; }
    public string? Campaign { get; set; }
    public string? ConfigurationName { get; set; }
    public bool? SecondHalf { get; set; }
    public int? SurvivorScore { get; set; }
    public int? InfectedScore { get; set; }
    public string? Feed { get; set; }
    public string? Camera { get; set; }
    public List<ClipPlayer> Players { get; set; } = [];

    public bool Published => PublishedAtUtc != null;
    public string Place => Campaign ?? Map ?? Broadcast.ServerName;
}
