using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Core.Modules.Broadcasts;

public class Broadcast
{
    public int Id { get; set; }
    public int? GameServerId { get; set; }
    public GameServer? GameServer { get; set; }
    public string ServerName { get; set; } = null!;
    public string VideoId { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime RecordedUntilUtc { get; set; }
    public List<BroadcastMark> Marks { get; set; } = [];
}
