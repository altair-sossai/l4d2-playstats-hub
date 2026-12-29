namespace L4D2PlayStats.Hub.Core.Modules.Broadcasts;

public class BroadcastMark
{
    public int Id { get; set; }
    public int BroadcastId { get; set; }
    public DateTime CapturedAtUtc { get; set; }
    public double PositionInSeconds { get; set; }
}
