namespace L4D2PlayStats.Hub.Web.Models.Servers;

public class BroadcastOnAirCommand
{
    public string? VideoId { get; init; }
    public DateTimeOffset? CapturedAt { get; init; }
    public double? PositionInSeconds { get; init; }
}
