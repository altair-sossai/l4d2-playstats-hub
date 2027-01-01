namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

public class IncidentChatLine
{
    public double Seconds { get; init; }
    public string? Name { get; init; }
    public bool TeamOnly { get; init; }
    public string? Text { get; init; }
}
