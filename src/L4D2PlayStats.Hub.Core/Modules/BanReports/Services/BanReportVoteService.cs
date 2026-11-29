using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Services;

public class BanReportVoteService(
    HubDbContext dbContext,
    HubState hubState,
    IClock clock,
    ISettingsService settingsService,
    IBanService banService,
    IActionPauseService pauseService,
    ICommunityPlayerService communityPlayerService,
    IPlayerConnectionService playerConnectionService) : IBanReportVoteService
{
    public async Task<BanReportTally> TallyAsync(int reportId, CancellationToken cancellationToken = default)
    {
        var tallies = await TalliesAsync([reportId], cancellationToken);

        return tallies[reportId];
    }

    public async Task<Dictionary<int, BanReportTally>> TalliesAsync(IReadOnlyCollection<int> reportIds, CancellationToken cancellationToken = default)
    {
        List<int> ids = [.. reportIds.Distinct()];

        var counts = await Votes()
            .AsNoTracking()
            .Where(vote => ids.Contains(vote.ReportId))
            .GroupBy(vote => new { vote.ReportId, vote.InFavor, Annulled = vote.AnnulledAtUtc != null })
            .Select(group => new { group.Key.ReportId, group.Key.InFavor, group.Key.Annulled, Votes = group.Count() })
            .ToListAsync(cancellationToken);

        return ids.ToDictionary(id => id, id =>
        {
            var own = counts.Where(count => count.ReportId == id).ToList();

            return new BanReportTally(
                own.Where(count => count is { InFavor: true, Annulled: false }).Sum(count => count.Votes),
                own.Where(count => count is { InFavor: false, Annulled: false }).Sum(count => count.Votes),
                own.Where(count => count.Annulled).Sum(count => count.Votes));
        });
    }

    public Task<Page<BanReportVote>> PageAsync(int reportId, int page, int size, CancellationToken cancellationToken = default)
    {
        return Votes()
            .AsNoTracking()
            .Where(vote => vote.ReportId == reportId)
            .OrderByDescending(vote => vote.ChangedAtUtc ?? vote.CreatedAtUtc)
            .ThenByDescending(vote => vote.Id)
            .ToPageAsync(page, size, cancellationToken);
    }

    public Task<BanReportVote?> OfVoterAsync(int reportId, long voterId, CancellationToken cancellationToken = default)
    {
        return Votes().AsNoTracking().FirstOrDefaultAsync(vote => vote.ReportId == reportId && vote.VoterId == voterId, cancellationToken);
    }

    public Task<Dictionary<int, bool>> AllOfVoterAsync(IReadOnlyCollection<int> reportIds, long voterId, CancellationToken cancellationToken = default)
    {
        List<int> ids = [.. reportIds.Distinct()];

        return Votes()
            .AsNoTracking()
            .Where(vote => ids.Contains(vote.ReportId) && vote.VoterId == voterId && vote.AnnulledAtUtc == null)
            .ToDictionaryAsync(vote => vote.ReportId, vote => vote.InFavor, cancellationToken);
    }

    public async Task<Dictionary<long, HashSet<long>>> RelatedAsync(int reportId, CancellationToken cancellationToken = default)
    {
        var report = await dbContext.Set<BanReport>().AsNoTracking().FirstOrDefaultAsync(item => item.Id == reportId, cancellationToken);

        if (report == null)
            return [];

        var voters = await Votes().AsNoTracking().Where(vote => vote.ReportId == reportId).Select(vote => vote.VoterId).ToListAsync(cancellationToken);

        return await playerConnectionService.SharedAsync([.. voters, report.CommunityId, report.RequestedBy], cancellationToken);
    }

    public async Task<string?> ObstacleAsync(BanReport report, long voterId, CancellationToken cancellationToken = default)
    {
        if (report.Status != BanReportStatus.Voting)
            return AppConsts.BanReportNotVotingMessage;

        if (await pauseService.IsPausedAsync(SiteAction.BanVotes, cancellationToken))
            return AppConsts.BanReportVotesPausedMessage;

        if (report.VotingPausedAtUtc == null && report.VotingEndsAtUtc <= clock.UtcNow)
            return AppConsts.BanReportNotVotingMessage;

        if (voterId == report.CommunityId)
            return AppConsts.BanReportAccusedVoteMessage;

        if (await banService.IsBannedAsync(voterId, BanScopes.Servers | BanScopes.BanVotes, cancellationToken))
            return AppConsts.BanReportBannedVoteMessage;

        var settings = await settingsService.GetAsync<BanReportSettings>(cancellationToken);

        return await communityPlayerService.MatchesAsync(voterId, cancellationToken) < settings.MinimumMatchesToVote ? AppConsts.BanReportVoteTooFewMatchesMessage : null;
    }

    public async Task VoteAsync(int reportId, long voterId, bool inFavor, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await dbContext.Set<BanReport>().AsNoTracking().FirstOrDefaultAsync(item => item.Id == reportId, cancellationToken) ?? throw new BanReportException(AppConsts.BanReportNotFoundMessage);

            if (await ObstacleAsync(report, voterId, cancellationToken) is { } obstacle)
                throw new BanReportException(obstacle);

            var now = clock.UtcNow;
            var vote = await Votes().FirstOrDefaultAsync(item => item.ReportId == reportId && item.VoterId == voterId, cancellationToken);

            if (vote is { AnnulledAtUtc: not null })
                throw new BanReportException(AppConsts.BanReportVoteAnnulledMessage);

            if (vote == null)
                Votes().Add(new BanReportVote { ReportId = reportId, VoterId = voterId, InFavor = inFavor, CreatedAtUtc = now });
            else if (vote.InFavor != inFavor)
            {
                vote.InFavor = inFavor;
                vote.ChangedAtUtc = now;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task AnnulAsync(int reportId, int voteId, bool annulled, long? administratorId, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await dbContext.Set<BanReport>().AsNoTracking().FirstOrDefaultAsync(item => item.Id == reportId, cancellationToken) ?? throw new BanReportException(AppConsts.BanReportNotFoundMessage);

            if (report.Status != BanReportStatus.Voting)
                throw new BanReportException(AppConsts.BanReportNotVotingMessage);

            if (report.CommunityId == administratorId)
                throw new BanReportException(AppConsts.BanReportOwnDecisionMessage);

            var vote = await Votes().FirstOrDefaultAsync(item => item.Id == voteId && item.ReportId == reportId, cancellationToken) ?? throw new BanReportException(AppConsts.BanReportVoteNotFoundMessage);

            vote.AnnulledAtUtc = annulled ? clock.UtcNow : null;
            vote.AnnulledBy = annulled ? administratorId : null;
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private DbSet<BanReportVote> Votes()
    {
        return dbContext.Set<BanReportVote>();
    }
}
