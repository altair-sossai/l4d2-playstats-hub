using L4D2PlayStats.Hub.Core.Modules.BanReports;

namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportVoteRow(BanReportVote Vote, string Name, IReadOnlyList<string> Related);
