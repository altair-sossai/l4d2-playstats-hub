using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportOutcomeModel(BanReport Report, BanReportTally Tally);
