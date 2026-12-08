using L4D2PlayStats.Hub.Core.Modules.Queue.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Queue;

public class QueueGame
{
    public int GameServerId { get; set; }
    public QueueTeam? WinningTeam { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
