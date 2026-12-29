using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportRow(BanReport Report, string Name, string Requester, BanReportTally Tally, bool? MyVote, int? ClipId);
