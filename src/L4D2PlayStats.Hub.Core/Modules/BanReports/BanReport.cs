using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.Clips;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports;

public class BanReport
{
    public int Id { get; set; }
    public long CommunityId { get; set; }
    public long? OpenCommunityId { get; set; }
    public string? Name { get; set; }
    public string Reason { get; set; } = null!;
    public int? ClipId { get; set; }
    public Clip? Clip { get; set; }
    public long RequestedBy { get; set; }
    public string? RequestedByName { get; set; }
    public BanReportStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
    public BanScopes Scopes { get; set; }
    public int? BanMinutes { get; set; }
    public DateTime? BanEndsAtUtc { get; set; }
    public string? BanReason { get; set; }
    public DateTime? VotingStartedAtUtc { get; set; }
    public DateTime? VotingEndsAtUtc { get; set; }
    public DateTime? VotingPausedAtUtc { get; set; }
    public DateTime? VotingClosedAtUtc { get; set; }
    public int MinimumVotes { get; set; }
    public int MinimumPercent { get; set; }
    public bool EndsAtMinimumVotes { get; set; }
    public long? OpenedBy { get; set; }
    public string? OpenedByName { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    public long? ClosedBy { get; set; }
    public string? ClosedByName { get; set; }
    public string? Decision { get; set; }
    public List<BanReportVote> Votes { get; set; } = [];
}
