namespace L4D2PlayStats.Hub.Web.Models.BanReports;

public record BanReportVotersModel(BanReportPageModel Page, string Side, IReadOnlyList<BanReportVoteRow> Votes);
