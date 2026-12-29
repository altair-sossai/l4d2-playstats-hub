using L4D2PlayStats.Hub.Core.Infrastructure.Models;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportListModel(Page<BanReportRow> Rows, string Tab, string Empty, TimeZoneInfo TimeZone);
