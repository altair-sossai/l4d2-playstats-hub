using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Extensions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Queries;

public class BanReportQuery(
    IBanReportService reportService,
    IBanReportVoteService voteService,
    IPlayerNameService playerNameService,
    IPlayerMatchService playerMatchService,
    ISettingsService settingsService,
    ISiteClock siteClock) : IBanReportQuery
{
    public async Task<BanRequestResult?> PublicAsync(int reportId, CancellationToken cancellationToken = default)
    {
        var report = await reportService.FindAsync(reportId, cancellationToken);

        if (report == null || !report.IsVisibleTo(null, false))
            return null;

        var settings = await settingsService.GetAsync<BanReportSettings>(cancellationToken);
        var names = await playerNameService.NamesAsync([report.CommunityId, report.RequestedBy], cancellationToken);
        var encounters = await playerMatchService.EncountersAsync(report.RequestedBy, report.CommunityId, cancellationToken);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);

        return new BanRequestResult
        {
            Id = report.Id,
            Player = PlayerResults.Reference(report.CommunityId, names[report.CommunityId]),
            Status = report.Status,
            Reason = report.Reason,
            RequestedBy = PlayerResults.Reference(report.RequestedBy, names[report.RequestedBy]),
            RequestedAt = ResultDates.Utc(report.CreatedAtUtc),
            MatchesTogether = encounters.Together,
            MatchesAgainst = encounters.Against,
            LastMatchAt = encounters.LastAt == null ? null : SiteTime.ToUtc(encounters.LastAt.Value, timeZone),
            Proposal = report.ShowsProposal() ? Proposal(report) : null,
            Voting = report.VotingStartedAtUtc == null ? null : await VotingAsync(report, settings, cancellationToken),
            Answer = ResultTexts.OrNull(report.Decision),
            ClosedAt = ResultDates.Utc(report.ClosedAtUtc)
        };
    }

    private static BanProposalResult Proposal(BanReport report)
    {
        var duration = report.ProposedDuration();

        return new BanProposalResult
        {
            Scopes = [.. report.Scopes.Each()],
            DurationInMinutes = duration.Minutes,
            EndsAt = ResultDates.Utc(duration.EndsAtUtc),
            IsPermanent = duration.IsPermanent,
            Reason = ResultTexts.OrNull(report.BanReason)
        };
    }

    private async Task<BanRequestVotingResult> VotingAsync(BanReport report, BanReportSettings settings, CancellationToken cancellationToken)
    {
        var tally = await voteService.TallyAsync(report.Id, cancellationToken);

        return new BanRequestVotingResult
        {
            StartedAt = ResultDates.Utc(report.VotingStartedAtUtc!.Value),
            EndsAt = ResultDates.Utc(report.VotingEndsAtUtc),
            IsPaused = report.VotingPausedAtUtc != null,
            ClosedAt = ResultDates.Utc(report.VotingClosedAtUtc),
            MinimumVotes = report.MinimumVotes,
            MinimumPercent = report.MinimumPercent,
            EndsAtMinimumVotes = report.EndsAtMinimumVotes,
            InFavor = tally.Yes,
            Against = tally.No,
            InFavorPercent = tally.YesPercent,
            AgainstPercent = tally.NoPercent,
            MissingVotes = report.MissingVotes(tally),
            IsApproved = report.IsApprovedBy(tally),
            Voters = report.ListsVoters(settings, false) ? await VotersAsync(report.Id, cancellationToken) : null
        };
    }

    private async Task<IReadOnlyList<BanRequestVoterResult>> VotersAsync(int reportId, CancellationToken cancellationToken)
    {
        var votes = await voteService.AllAsync(reportId, cancellationToken);
        var names = await playerNameService.NamesAsync([.. votes.Select(vote => vote.VoterId).Distinct()], cancellationToken);

        return
        [
            .. votes.Select(vote => new BanRequestVoterResult
            {
                Player = PlayerResults.Reference(vote.VoterId, names[vote.VoterId]),
                InFavor = vote.AnnulledAtUtc == null ? vote.InFavor : null,
                IsAnnulled = vote.AnnulledAtUtc != null,
                VotedAt = ResultDates.Utc(vote.ChangedAtUtc ?? vote.CreatedAtUtc)
            })
        ];
    }
}
