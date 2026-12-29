using System.Globalization;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Extensions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Enums;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Models;
using L4D2PlayStats.Hub.Core.Modules.Notifications.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Services;

public class BanReportService(
    HubDbContext dbContext,
    HubState hubState,
    IClock clock,
    ISettingsService settingsService,
    IBanService banService,
    IBanReportVoteService voteService,
    IActionPauseService pauseService,
    IClipService clipService,
    ICommunityPlayerService communityPlayerService,
    IPlayerMatchService playerMatchService,
    IPlayerNameService playerNameService,
    INotificationService notifications) : IBanReportService
{
    private static readonly BanReportStatus[] Published = [BanReportStatus.Banned, BanReportStatus.Refused, BanReportStatus.Rejected, BanReportStatus.Superseded];
    private static readonly BanReportStatus[] Opened = [BanReportStatus.Pending, BanReportStatus.Voting, BanReportStatus.AwaitingDecision];
    private static readonly BanReportStatus[] Waiting = [BanReportStatus.Pending, BanReportStatus.AwaitingDecision];
    private static readonly BanReportStatus[] TurnedDown = [BanReportStatus.Refused, BanReportStatus.Rejected];

    public Task<BanReport?> FindAsync(int reportId, CancellationToken cancellationToken = default)
    {
        return Reports().AsNoTracking().FirstOrDefaultAsync(report => report.Id == reportId, cancellationToken);
    }

    public Task<Page<BanReport>> PublicPageAsync(BanReportListFilter filter, int page, int size, CancellationToken cancellationToken = default)
    {
        var statuses = filter == BanReportListFilter.Open ? Opened : Published;

        return Newest(Reports().AsNoTracking().Where(report => report.PublishedAtUtc != null && statuses.Contains(report.Status))).ToPageAsync(page, size, cancellationToken);
    }

    public Task<Page<BanReport>> OfPlayerAsync(long requesterId, int page, int size, CancellationToken cancellationToken = default)
    {
        return Newest(Reports().AsNoTracking().Where(report => report.RequestedBy == requesterId)).ToPageAsync(page, size, cancellationToken);
    }

    public Task<Page<BanReport>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default)
    {
        return search
            .Apply(Reports().AsNoTracking(), report => report.CommunityId, report => report.Name, report => report.RequestedByName, report => report.Reason)
            .OrderBy(report => Waiting.Contains(report.Status) ? 0 : report.Status == BanReportStatus.Voting ? 1 : 2)
            .ThenByDescending(report => report.CreatedAtUtc)
            .ThenByDescending(report => report.Id)
            .ToPageAsync(page, size, cancellationToken);
    }

    public Task<int> WaitingAsync(CancellationToken cancellationToken = default)
    {
        return Reports().CountAsync(report => Waiting.Contains(report.Status), cancellationToken);
    }

    public async Task<string?> ObstacleAsync(long requesterId, long? accusedId, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<BanReportSettings>(cancellationToken);

        if (await pauseService.IsPausedAsync(SiteAction.BanRequests, cancellationToken))
            return AppConsts.BanReportPausedMessage;

        if (await banService.IsBannedAsync(requesterId, BanScopes.BanRequests, cancellationToken))
            return AppConsts.BanReportBlockedMessage;

        if (await communityPlayerService.MatchesAsync(requesterId, cancellationToken) < settings.MinimumMatchesToAsk)
            return AppConsts.BanReportTooFewMatchesMessage;

        if (await Reports().CountAsync(report => report.RequestedBy == requesterId && Opened.Contains(report.Status), cancellationToken) >= settings.OpenPerPlayer)
            return AppConsts.BanReportLimitMessage;

        return accusedId == null ? null : await AccusedObstacleAsync(requesterId, accusedId.Value, settings, cancellationToken);
    }

    public async Task<BanReport> AskAsync(long requesterId, string? requesterName, long? accusedId, string? reason, int? clipId, CancellationToken cancellationToken = default)
    {
        if (accusedId == null || !SteamIds.IsValid(accusedId.Value))
            throw new BanReportException(AppConsts.BanReportInvalidPlayerMessage);

        var text = Text.Clip(reason, AppConsts.BanReportReasonMaxLength) ?? throw new BanReportException(AppConsts.BanReportReasonMessage);

        await using (await hubState.LockAsync(cancellationToken))
        {
            if (await ObstacleAsync(requesterId, accusedId, cancellationToken) is { } obstacle)
                throw new BanReportException(obstacle);

            if (clipId != null && await clipService.FindOfAccusedAsync(clipId.Value, requesterId, accusedId.Value, cancellationToken) == null)
                throw new BanReportException(AppConsts.BanReportClipMessage);

            var report = new BanReport
            {
                CommunityId = accusedId.Value,
                OpenCommunityId = accusedId.Value,
                Name = Text.Clip(await playerNameService.RealNameAsync(accusedId.Value, cancellationToken), AppConsts.LivePlayerNameMaxLength),
                Reason = text,
                ClipId = clipId,
                RequestedBy = requesterId,
                RequestedByName = Text.Clip(requesterName, AppConsts.LivePlayerNameMaxLength),
                Status = BanReportStatus.Pending,
                CreatedAtUtc = clock.UtcNow,
                Scopes = BanScopes.Servers
            };

            Reports().Add(report);
            await dbContext.SaveChangesAsync(cancellationToken);

            notifications.SendAdministrators(Message(report, "{0} asked for the ban of {1}.", requesterId, report.CommunityId));
            await dbContext.SaveChangesAsync(cancellationToken);

            return report;
        }
    }

    public async Task CancelAsync(int reportId, long requesterId, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await Reports().FirstOrDefaultAsync(item => item.Id == reportId && item.RequestedBy == requesterId, cancellationToken);

            if (report is not { Status: BanReportStatus.Pending })
                throw new BanReportException(AppConsts.BanReportNothingToCancelMessage);

            Close(report, BanReportStatus.Cancelled, new BanActor(requesterId, report.RequestedByName), null);
            notifications.SendAdministrators(Message(report, "{0} cancelled the request for the ban of {1}.", requesterId, report.CommunityId));
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task OpenVoteAsync(int reportId, BanProposal proposal, int hours, BanActor actor, CancellationToken cancellationToken = default)
    {
        Check(proposal);

        if (hours is < 1 or > AppConsts.BanReportMaxVotingHours)
            throw new BanReportException(AppConsts.BanReportHoursMessage);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await OpenAsync(reportId, actor, cancellationToken);

            if (report.Status != BanReportStatus.Pending)
                throw new BanReportException(AppConsts.BanReportClosedMessage);

            var settings = await settingsService.GetAsync<BanReportSettings>(cancellationToken);
            var now = clock.UtcNow;

            report.Status = BanReportStatus.Voting;
            report.Scopes = proposal.Scopes;
            report.BanMinutes = proposal.Minutes;
            report.BanEndsAtUtc = proposal.EndsAtUtc;
            report.BanReason = Text.Clip(proposal.Reason, AppConsts.BanReasonMaxLength);
            report.PublishedAtUtc = now;
            report.VotingStartedAtUtc = now;
            report.VotingEndsAtUtc = now.AddHours(hours);
            report.VotingPausedAtUtc = await pauseService.IsPausedAsync(SiteAction.BanVotes, cancellationToken) ? now : null;
            report.MinimumVotes = settings.MinimumVotes;
            report.MinimumPercent = settings.MinimumPercent;
            report.EndsAtMinimumVotes = settings.EndsAtMinimumVotes;
            report.OpenedBy = actor.CommunityId;
            report.OpenedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength);
            notifications.SendEveryone(Message(report, "The community is voting on the ban of {0}. Read the request and vote in favor or against.", report.CommunityId));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task CloseVoteAsync(int reportId, BanActor actor, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await OpenAsync(reportId, actor, cancellationToken);

            if (report.Status != BanReportStatus.Voting)
                throw new BanReportException(AppConsts.BanReportNotVotingMessage);

            await CountAsync(report, actor, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task ReopenVoteAsync(int reportId, BanActor actor, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await Reports().FirstOrDefaultAsync(item => item.Id == reportId, cancellationToken) ?? throw new BanReportException(AppConsts.BanReportNotFoundMessage);
            var now = clock.UtcNow;

            if (report.CommunityId == actor.CommunityId)
                throw new BanReportException(AppConsts.BanReportOwnDecisionMessage);

            if (!report.CanReopen(now))
                throw new BanReportException(AppConsts.BanReportNotReopenMessage);

            if (await Reports().AnyAsync(item => item.OpenCommunityId == report.CommunityId && item.Id != report.Id, cancellationToken))
                throw new BanReportException(AppConsts.BanReportAlreadyOpenMessage);

            report.Status = BanReportStatus.Voting;
            report.OpenCommunityId = report.CommunityId;
            report.VotingClosedAtUtc = null;
            report.EndsAtMinimumVotes = false;
            report.VotingPausedAtUtc = await pauseService.IsPausedAsync(SiteAction.BanVotes, cancellationToken) ? now : null;
            report.ClosedAtUtc = null;
            report.ClosedBy = null;
            report.ClosedByName = null;
            report.Decision = null;
            notifications.SendEveryone(Message(report, "The vote on the ban of {0} was opened again and goes on until its deadline.", report.CommunityId));

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<int> ApplyRulesAsync(BanActor actor, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var settings = await settingsService.GetAsync<BanReportSettings>(cancellationToken);
            var reports = await Reports()
                .Where(report => report.Status == BanReportStatus.Voting && report.CommunityId != actor.CommunityId)
                .Where(report => report.MinimumVotes != settings.MinimumVotes || report.MinimumPercent != settings.MinimumPercent || report.EndsAtMinimumVotes != settings.EndsAtMinimumVotes)
                .ToListAsync(cancellationToken);

            foreach (var report in reports)
            {
                report.MinimumVotes = settings.MinimumVotes;
                report.MinimumPercent = settings.MinimumPercent;
                report.EndsAtMinimumVotes = settings.EndsAtMinimumVotes;
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return reports.Count;
        }
    }

    public async Task BanAsync(int reportId, BanProposal proposal, string? note, BanActor actor, CancellationToken cancellationToken = default)
    {
        Check(proposal);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await OpenAsync(reportId, actor, cancellationToken);
            var voted = report.Status == BanReportStatus.AwaitingDecision;
            var request = new BanRequest(report.CommunityId, report.Name, proposal.EndsAt(clock.UtcNow), proposal.Reason) { Scopes = proposal.Scopes, ReportId = report.Id, OnlyMissingScopes = true };

            report.Scopes = proposal.Scopes;
            report.BanMinutes = proposal.Minutes;
            report.BanEndsAtUtc = proposal.EndsAtUtc;
            report.BanReason = Text.Clip(proposal.Reason, AppConsts.BanReasonMaxLength);
            report.PublishedAtUtc ??= clock.UtcNow;
            Close(report, BanReportStatus.Banned, actor, note);
            notifications.SendEveryone(Message(report, voted ? "{0} was banned after the vote of the community." : "{0} was banned by the administration after a request.", report.CommunityId));

            switch (await banService.AddAsync(request, actor, cancellationToken))
            {
                case BanSaveResult.AlreadyBanned:
                    throw new BanReportException(AppConsts.BanReportAlreadyBannedMessage);
                case BanSaveResult.InvalidEnd:
                    throw new BanReportException(AppConsts.BanReportEndMessage);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task RefuseAsync(int reportId, string? reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        var text = Text.Clip(reason, AppConsts.BanReportDecisionMaxLength) ?? throw new BanReportException(AppConsts.BanReportRefusalMessage);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var report = await OpenAsync(reportId, actor, cancellationToken);

            Refuse(report, text, actor);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<int> RefusePendingOfAsync(long requesterId, string reason, BanActor actor, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var reports = await Reports().Where(report => report.RequestedBy == requesterId && report.Status == BanReportStatus.Pending && report.CommunityId != actor.CommunityId).ToListAsync(cancellationToken);

            foreach (var report in reports)
                Refuse(report, reason, actor);

            await dbContext.SaveChangesAsync(cancellationToken);

            return reports.Count;
        }
    }

    public async Task<int> RefreshAsync(CancellationToken cancellationToken = default)
    {
        if (!await Reports().AnyAsync(report => Opened.Contains(report.Status), cancellationToken))
            return 0;

        await using (await hubState.LockAsync(cancellationToken))
        {
            var reports = await Reports().Where(report => Opened.Contains(report.Status)).ToListAsync(cancellationToken);
            var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
            var paused = !modules.IsEnabled(HubModule.BanRequests) || await pauseService.IsPausedAsync(SiteAction.BanVotes, cancellationToken);
            var tallies = await voteService.TalliesAsync([.. reports.Select(report => report.Id)], cancellationToken);
            var now = clock.UtcNow;
            var closed = 0;

            foreach (var report in reports)
            {
                Pause(report, paused, now);

                if (report.Status != BanReportStatus.Voting && await SupersededAsync(report, cancellationToken))
                {
                    Close(report, BanReportStatus.Superseded, new BanActor(null, null), null);
                    notifications.Send(report.RequestedBy, Message(report, "Your request for the ban of {0} was closed: the player is already banned.", report.CommunityId));
                    closed++;
                }
                else if (report.Status == BanReportStatus.Voting && !paused && report.HasEnded(tallies[report.Id], now))
                {
                    await CountAsync(report, new BanActor(null, null), cancellationToken);
                    closed++;
                }
            }

            await dbContext.SaveChangesAsync(cancellationToken);

            return closed;
        }
    }

    private async Task<string?> AccusedObstacleAsync(long requesterId, long accusedId, BanReportSettings settings, CancellationToken cancellationToken)
    {
        if (accusedId == requesterId)
            return AppConsts.BanReportSelfMessage;

        if (await banService.IsBannedAsync(accusedId, BanScopes.Servers, cancellationToken))
            return AppConsts.BanReportAlreadyBannedMessage;

        if (await Reports().AnyAsync(report => report.OpenCommunityId == accusedId, cancellationToken))
            return AppConsts.BanReportAlreadyOpenMessage;

        if ((await playerMatchService.EncountersAsync(requesterId, accusedId, cancellationToken)).Matches == 0)
            return AppConsts.BanReportNeverPlayedMessage;

        var since = clock.UtcNow.AddDays(-settings.DaysBetween);
        var recent = await Reports().AnyAsync(report => report.CommunityId == accusedId && TurnedDown.Contains(report.Status) && report.ClosedAtUtc > since, cancellationToken);

        return recent ? AppConsts.BanReportTooSoonMessage : null;
    }

    private async Task<BanReport> OpenAsync(int reportId, BanActor actor, CancellationToken cancellationToken)
    {
        var report = await Reports().FirstOrDefaultAsync(item => item.Id == reportId, cancellationToken) ?? throw new BanReportException(AppConsts.BanReportNotFoundMessage);

        if (!report.Status.IsOpen())
            throw new BanReportException(AppConsts.BanReportClosedMessage);

        if (report.CommunityId == actor.CommunityId)
            throw new BanReportException(AppConsts.BanReportOwnDecisionMessage);

        return report;
    }

    private async Task CountAsync(BanReport report, BanActor actor, CancellationToken cancellationToken)
    {
        var tally = await voteService.TallyAsync(report.Id, cancellationToken);

        report.VotingClosedAtUtc = clock.UtcNow;
        report.VotingPausedAtUtc = null;

        if (report.IsApprovedBy(tally))
        {
            report.Status = BanReportStatus.AwaitingDecision;
            notifications.SendEveryone(Message(report, "The vote on the ban of {0} ended in favor. The administration decides now.", report.CommunityId));
            notifications.SendAdministrators(Message(report, "The community voted in favor of the ban of {0}. Apply the ban or refuse it.", report.CommunityId));

            return;
        }

        Close(report, BanReportStatus.Rejected, actor, null);
        notifications.SendEveryone(Message(report, "The vote on the ban of {0} ended and the player was not banned.", report.CommunityId));
    }

    private async Task<bool> SupersededAsync(BanReport report, CancellationToken cancellationToken)
    {
        var bans = await banService.ActiveListAsync(report.CommunityId, cancellationToken);
        var blocked = bans.Select(ban => ban.Scopes).Join();

        return (report.Scopes & ~blocked) == BanScopes.None;
    }

    private void Refuse(BanReport report, string reason, BanActor actor)
    {
        var published = report.PublishedAtUtc != null;

        Close(report, BanReportStatus.Refused, actor, reason);
        notifications.Send(report.RequestedBy, Message(report, "The administration refused your request for the ban of {0}: {1}", report.CommunityId, reason));

        if (published)
            notifications.SendEveryone(Message(report, "The administration refused the request for the ban of {0}.", report.CommunityId));
    }

    private void Close(BanReport report, BanReportStatus status, BanActor actor, string? decision)
    {
        report.Status = status;
        report.OpenCommunityId = null;
        report.ClosedAtUtc = clock.UtcNow;
        report.ClosedBy = actor.CommunityId;
        report.ClosedByName = Text.Clip(actor.Name, AppConsts.LivePlayerNameMaxLength);
        report.Decision = Text.Clip(decision, AppConsts.BanReportDecisionMaxLength);

        if (report.VotingStartedAtUtc != null)
            report.VotingClosedAtUtc ??= clock.UtcNow;
    }

    private void Check(BanProposal proposal)
    {
        if (proposal.Scopes == BanScopes.None)
            throw new BanReportException(AppConsts.BanReportScopesMessage);

        if (proposal.EndsAtUtc <= clock.UtcNow)
            throw new BanReportException(AppConsts.BanReportEndMessage);
    }

    private DbSet<BanReport> Reports()
    {
        return dbContext.Set<BanReport>();
    }

    private static void Pause(BanReport report, bool paused, DateTime now)
    {
        if (report.Status != BanReportStatus.Voting)
            return;

        if (paused)
        {
            report.VotingPausedAtUtc ??= now;

            return;
        }

        if (report.VotingPausedAtUtc == null)
            return;

        report.VotingEndsAtUtc += now - report.VotingPausedAtUtc.Value;
        report.VotingPausedAtUtc = null;
    }

    private static IQueryable<BanReport> Newest(IQueryable<BanReport> reports)
    {
        return reports.OrderByDescending(report => report.CreatedAtUtc).ThenByDescending(report => report.Id);
    }

    private static NotificationMessage Message(BanReport report, string text, params object[] values)
    {
        return new NotificationMessage(NotificationTopic.Bans, text, string.Format(CultureInfo.InvariantCulture, AppConsts.BanReportPathFormat, report.Id), values);
    }
}
