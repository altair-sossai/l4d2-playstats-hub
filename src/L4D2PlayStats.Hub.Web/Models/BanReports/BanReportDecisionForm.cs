using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public class BanReportDecisionForm
{
    public List<BanScopes> Scopes { get; set; } = [];
    public string? Duration { get; set; }
    public string? EndsAt { get; set; }
    public string? Reason { get; set; }
    public string? Note { get; set; }
    public int Hours { get; set; }
}
