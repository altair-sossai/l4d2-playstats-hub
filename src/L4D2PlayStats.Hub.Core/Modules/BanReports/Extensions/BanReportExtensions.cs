using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Extensions;

public static class BanReportExtensions
{
    public static bool IsOpen(this BanReportStatus status)
    {
        return status is BanReportStatus.Pending or BanReportStatus.Voting or BanReportStatus.AwaitingDecision;
    }

    public static bool IsVisibleTo(this BanReport report, long? viewerId, bool administrator)
    {
        return administrator || report.PublishedAtUtc != null || (viewerId != null && report.RequestedBy == viewerId);
    }

    public static bool CanReopen(this BanReport report, DateTime now)
    {
        var ended = report.Status is BanReportStatus.Superseded or BanReportStatus.Rejected or BanReportStatus.AwaitingDecision;

        return ended && report.VotingStartedAtUtc != null && report.VotingEndsAtUtc > now;
    }

    public static bool IsApprovedBy(this BanReport report, BanReportTally tally)
    {
        return tally.Approves(report.MinimumVotes, report.MinimumPercent);
    }

    public static bool HasEnded(this BanReport report, BanReportTally tally, DateTime now)
    {
        return report.VotingEndsAtUtc <= now || report.EndsAtMinimumVotes && report.MissingVotes(tally) == 0;
    }

    public static int MissingVotes(this BanReport report, BanReportTally tally)
    {
        return Math.Max(0, report.MinimumVotes - tally.Total);
    }

    public static BanProposal Proposal(this BanReport report)
    {
        return new BanProposal(report.Scopes, report.BanMinutes, report.BanEndsAtUtc, report.BanReason);
    }
}
