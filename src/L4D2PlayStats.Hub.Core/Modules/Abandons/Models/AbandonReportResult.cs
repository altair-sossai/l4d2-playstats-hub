using L4D2PlayStats.Hub.Core.Modules.Abandons.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Models;

public record AbandonReportResult(AbandonOutcome Outcome, Abandon? Abandon = null);
