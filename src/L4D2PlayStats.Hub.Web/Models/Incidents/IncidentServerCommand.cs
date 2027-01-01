using L4D2PlayStats.Hub.Core.Modules.Incidents.Enums;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

namespace L4D2PlayStats.Hub.Web.Models.Incidents;

public class IncidentServerCommand
{
    public string? CommunityId { get; init; }
    public string? Name { get; init; }
    public string? Map { get; init; }
    public IncidentKind? Kind { get; init; }
    public int SecondsAgo { get; init; }
    public IncidentDetails? Details { get; init; }
}
