using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Web.Models.BanReports;

namespace L4D2PlayStats.Hub.Web.Models.Bans;

public record BansIndexModel(PagedListModel<Ban> Bans, IReadOnlyList<Ban> Mine, string? Search, TimeZoneInfo TimeZone, BanReportsIndexModel? Requests, string? Tab);
