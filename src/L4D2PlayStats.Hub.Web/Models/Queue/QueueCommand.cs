namespace L4D2PlayStats.Hub.Web.Models.Queue;

public class QueueCommand
{
    public string? Player { get; set; }
    public string[]? Players { get; set; }
    public string[]? TeamA { get; set; }
    public string[]? TeamB { get; set; }
    public string[]? Winners { get; set; }
    public string[]? Losers { get; set; }
    public int? WinningTeam { get; set; }
    public int? Timeout { get; set; }
}
