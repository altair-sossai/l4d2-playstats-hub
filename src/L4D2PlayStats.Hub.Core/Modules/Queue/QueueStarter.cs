using L4D2PlayStats.Hub.Core.Modules.Queue.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Queue;

public class QueueStarter
{
    public int Id { get; set; }
    public int GameServerId { get; set; }
    public long CommunityId { get; set; }
    public QueueTeam Team { get; set; }
}
