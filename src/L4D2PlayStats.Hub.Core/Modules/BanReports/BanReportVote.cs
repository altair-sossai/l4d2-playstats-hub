namespace L4D2PlayStats.Hub.Core.Modules.BanReports;

public class BanReportVote
{
    public int Id { get; set; }
    public int ReportId { get; set; }
    public long VoterId { get; set; }
    public bool InFavor { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ChangedAtUtc { get; set; }
    public DateTime? AnnulledAtUtc { get; set; }
    public long? AnnulledBy { get; set; }
}
