namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportListModel(PagedListModel<BanReportRow> Rows, string Tab, string Empty, TimeZoneInfo TimeZone);
