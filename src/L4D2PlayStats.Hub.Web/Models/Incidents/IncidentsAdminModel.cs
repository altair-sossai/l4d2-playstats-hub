using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Incidents;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;

namespace L4D2PlayStats.Hub.Web.Models.Incidents;

public class IncidentsAdminModel
{
    public required Page<Incident> Damage { get; init; }
    public required Page<Incident> Deaths { get; init; }
    public required IncidentSettings Settings { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public string? Search { get; init; }
}
