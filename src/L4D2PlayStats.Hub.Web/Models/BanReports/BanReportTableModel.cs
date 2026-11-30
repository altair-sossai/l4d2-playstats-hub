namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportTableModel(IReadOnlyCollection<BanReportRow> Rows, TimeZoneInfo TimeZone, bool OnlyOpen, bool Administration);
