using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

public class IncidentReport
{
    public required long CommunityId { get; init; }
    public string? Name { get; init; }
    public string? Map { get; init; }
    public required IncidentKind Kind { get; init; }
    public required int SecondsAgo { get; init; }
    public required IncidentDetails Details { get; init; }
    public required string Reason { get; init; }
}
