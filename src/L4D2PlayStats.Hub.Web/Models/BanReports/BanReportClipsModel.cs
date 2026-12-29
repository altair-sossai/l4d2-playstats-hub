using L4D2PlayStats.Hub.Core.Modules.Clips;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportClipsModel(IReadOnlyCollection<Clip> Clips, int? ChosenId, TimeZoneInfo TimeZone);
