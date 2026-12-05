using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Streams;

public class StreamChannel
{
    public int Id { get; set; }
    public long CommunityId { get; set; }
    public StreamPlatform Platform { get; set; }
    public string? Channel { get; set; }
    public bool Hidden { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public long? ApprovedBy { get; set; }
    public StreamChannelRequest? Request { get; set; }
    public string? RequestedChannel { get; set; }
    public DateTime? RequestedAtUtc { get; set; }
    public StreamChannelRequest? RefusedRequest { get; set; }
    public string? RefusedChannel { get; set; }
    public string? RefusalReason { get; set; }
    public DateTime? RefusedAtUtc { get; set; }
    public long? RefusedBy { get; set; }
}
