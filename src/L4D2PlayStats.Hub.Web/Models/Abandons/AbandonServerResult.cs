using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;

namespace L4D2PlayStats.Hub.Web.Models.Abandons;

public class AbandonServerResult(AbandonReportResult result)
{
    public string Outcome { get; } = result.Outcome.ToString();
    public int Step { get; } = result.Abandon?.Step ?? 0;
    public int Points { get; } = result.Abandon?.Points ?? 0;
    public int BanInHours { get; } = result.Abandon?.BanInHours ?? 0;
}
