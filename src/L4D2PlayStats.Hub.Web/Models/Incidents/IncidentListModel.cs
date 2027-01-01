using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Incidents;

namespace L4D2PlayStats.Hub.Web.Models.Incidents;

public record IncidentListModel(Page<Incident> Incidents, string Tab, string? Search, TimeZoneInfo TimeZone);
