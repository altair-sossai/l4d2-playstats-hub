namespace L4D2PlayStats.Hub.Core.Modules.Queue;

public class QueueEntry
{
    public int Id { get; set; }
    public long CommunityId { get; set; }
    public long Position { get; set; }
    public int GameServerId { get; set; }
    public DateTime SeenAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public int TimeoutSeconds { get; set; }
}
