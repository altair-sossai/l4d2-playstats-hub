using L4D2PlayStats.Hub.Core.Modules.Incidents;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Web.Models.Clips;

namespace L4D2PlayStats.Hub.Web.Models.Incidents;

public class IncidentPageModel(Incident incident)
{
    public Incident Incident { get; } = incident;
    public IncidentDetails Details { get; } = incident.ReadDetails();
    public ClipPlayerModel? Video { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
}
