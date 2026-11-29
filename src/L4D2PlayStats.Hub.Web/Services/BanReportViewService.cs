using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Extensions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.BanReports;
using L4D2PlayStats.Hub.Web.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Services;

public class BanReportViewService(
    IBanReportService reportService,
    IBanReportVoteService voteService,
    IBanService banService,
    IPlayerNameService playerNameService,
    IPlayerMatchService playerMatchService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    IClock clock,
    ICurrentUser currentUser) : IBanReportViewService
{
    public async Task<BanReportsIndexModel> IndexAsync(bool ask, long? player, int openPage, int closedPage, int minePage, CancellationToken cancellationToken = default)
    {
        var me = currentUser.CommunityId;
        var size = AppConsts.BanReportsPageSize;
        var mine = me == null ? Page<BanReport>.Empty(size) : await reportService.OfPlayerAsync(me.Value, minePage, size, cancellationToken);
        var chosen = me != null && player != null && SteamIds.IsValid(player.Value) ? player : null;
        var names = chosen == null ? [] : await playerNameService.NamesAsync([chosen.Value], cancellationToken);

        return new BanReportsIndexModel
        {
            Open = await RowsAsync(await reportService.PublicPageAsync(BanReportListFilter.Open, openPage, size, cancellationToken), cancellationToken),
            Closed = await RowsAsync(await reportService.PublicPageAsync(BanReportListFilter.Closed, closedPage, size, cancellationToken), cancellationToken),
            Mine = await RowsAsync(mine, cancellationToken),
            SignedIn = me != null,
            Obstacle = me == null ? null : await reportService.ObstacleAsync(me.Value, null, cancellationToken),
            Asking = ask || chosen != null,
            Player = chosen,
            PlayerName = chosen == null ? null : names[chosen.Value],
            PlayerObstacle = chosen == null ? null : await reportService.ObstacleAsync(me!.Value, chosen, cancellationToken)
        };
    }

    public async Task<BanReportPageModel?> PageAsync(int reportId, int page, CancellationToken cancellationToken = default)
    {
        var report = await reportService.FindAsync(reportId, cancellationToken);
        var me = currentUser.CommunityId;
        var administrator = await currentUser.IsAdministratorAsync();

        if (report == null || !report.IsVisibleTo(me, administrator))
            return null;

        var settings = await settingsService.GetAsync<BanReportSettings>(cancellationToken);
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var names = await playerNameService.NamesAsync([report.CommunityId, report.RequestedBy], cancellationToken);
        var listed = report.VotingStartedAtUtc != null && (administrator || settings.ShowVoterNames);

        return new BanReportPageModel
        {
            Report = report,
            Name = names[report.CommunityId],
            Requester = names[report.RequestedBy],
            Tally = await voteService.TallyAsync(report.Id, cancellationToken),
            Encounters = await playerMatchService.EncountersAsync(report.RequestedBy, report.CommunityId, cancellationToken),
            Votes = listed ? await VotesAsync(report.Id, page, administrator, cancellationToken) : null,
            MyVote = me == null ? null : await voteService.OfVoterAsync(report.Id, me.Value, cancellationToken),
            VoteObstacle = me == null ? null : await voteService.ObstacleAsync(report, me.Value, cancellationToken),
            Settings = settings,
            Available = modules.AvailableBanScopes(),
            SignedIn = me != null,
            Administrator = administrator,
            Decides = administrator && report.Status.IsOpen() && report.CommunityId != me,
            Reopens = administrator && report.CommunityId != me && report.CanReopen(clock.UtcNow),
            Requested = me != null && report.RequestedBy == me,
            RequesterBlocked = administrator && await banService.IsBannedAsync(report.RequestedBy, BanScopes.BanRequests, cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        };
    }

    public async Task<BanReportButtonModel?> ButtonAsync(long communityId, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        if (!modules.IsEnabled(HubModule.BanRequests) || currentUser.CommunityId is not { } me || me == communityId)
            return null;

        return new BanReportButtonModel(BanReportUrls.Ask(communityId), await reportService.ObstacleAsync(me, communityId, cancellationToken));
    }

    public async Task<PagedListModel<BanReportRow>> RowsAsync(Page<BanReport> reports, CancellationToken cancellationToken = default)
    {
        var names = await playerNameService.NamesAsync([.. reports.Items.SelectMany(report => new[] { report.CommunityId, report.RequestedBy }).Distinct()], cancellationToken);
        List<int> ids = [.. reports.Items.Select(report => report.Id)];
        var tallies = await voteService.TalliesAsync(ids, cancellationToken);
        var mine = currentUser.CommunityId is { } me ? await voteService.AllOfVoterAsync(ids, me, cancellationToken) : [];

        return new PagedListModel<BanReportRow>(reports.Map(report => new BanReportRow(report, names[report.CommunityId], names[report.RequestedBy], tallies[report.Id], mine.TryGetValue(report.Id, out var inFavor) ? inFavor : null)));
    }

    private async Task<PagedListModel<BanReportVoteRow>> VotesAsync(int reportId, int page, bool administrator, CancellationToken cancellationToken)
    {
        var votes = await voteService.PageAsync(reportId, page, AppConsts.BanReportVotesPageSize, cancellationToken);
        var related = administrator ? await voteService.RelatedAsync(reportId, cancellationToken) : [];
        var names = await playerNameService.NamesAsync([.. votes.Items.Select(vote => vote.VoterId).Concat(related.Keys).Distinct()], cancellationToken);

        return new PagedListModel<BanReportVoteRow>(votes.Map(vote => new BanReportVoteRow(vote, names[vote.VoterId], [.. related.GetValueOrDefault(vote.VoterId, []).Select(id => names[id])])));
    }
}
