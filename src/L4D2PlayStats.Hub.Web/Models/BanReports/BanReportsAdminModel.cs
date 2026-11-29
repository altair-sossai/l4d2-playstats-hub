using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public class BanReportsAdminModel
{
    public required PagedListModel<BanReport> Requests { get; init; }
    public required int Waiting { get; init; }
    public required BanReportSettings Settings { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public string? Search { get; init; }
}
