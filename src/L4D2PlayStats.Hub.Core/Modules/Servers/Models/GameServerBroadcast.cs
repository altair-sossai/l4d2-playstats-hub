namespace L4D2PlayStats.Hub.Core.Modules.Servers.Models;

public class GameServerBroadcast
{
    public required string VideoId { get; init; }
    public DateTime ReceivedAtUtc { get; init; }
}
