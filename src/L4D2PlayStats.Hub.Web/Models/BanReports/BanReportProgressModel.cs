using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportProgressModel(BanReport Report, BanReportTally Tally, bool ShowStatus, bool? MyVote = null);
