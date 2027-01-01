using L4D2PlayStats.Hub.Core.Modules.Penalties.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Models;

public record AbandonReportResult(PenaltyOutcome Outcome, Abandon? Abandon = null);
