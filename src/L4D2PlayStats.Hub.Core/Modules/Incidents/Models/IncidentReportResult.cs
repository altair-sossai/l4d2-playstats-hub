using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Models;

public record IncidentReportResult(PenaltyOutcome Outcome, Incident Incident);
