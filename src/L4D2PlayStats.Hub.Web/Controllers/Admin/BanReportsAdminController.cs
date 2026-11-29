using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.BanReports;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route(AppConsts.BanReportsAdminUrl)]
[RequireModule(HubModule.BanRequests)]
public class BanReportsAdminController(
    IBanReportService reportService,
    IBanReportVoteService voteService,
    IBanReportViewService viewService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    IClock clock,
    ICurrentUser currentUser) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        var requests = await reportService.PageAsync(PlayerSearch.Of(q), page, AppConsts.BanReportsPageSize, cancellationToken);

        return View(new BanReportsAdminModel
        {
            Requests = await viewService.RowsAsync(requests, cancellationToken),
            Waiting = await reportService.WaitingAsync(cancellationToken),
            Settings = await settingsService.GetAsync<BanReportSettings>(cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken),
            Search = q?.Trim()
        });
    }

    [HttpPost("settings")]
    public async Task<IActionResult> Settings(BanReportSettings settings, bool applyToOpenVotes, CancellationToken cancellationToken)
    {
        await settingsService.SaveAsync(settings, cancellationToken);

        if (applyToOpenVotes)
            TempData[AppConsts.BanReportRulesTempData] = await reportService.ApplyRulesAsync(currentUser.BanActor(), cancellationToken);

        Saved();

        return Redirect(AdminTabs.Url(AppConsts.BanReportsAdminUrl, AppConsts.BanReportsSettingsTab));
    }

    [HttpPost("{reportId:int}/open")]
    public Task<IActionResult> Open(int reportId, BanReportDecisionForm form, CancellationToken cancellationToken)
    {
        return Run(reportId, async () => await reportService.OpenVoteAsync(reportId, await ProposalAsync(form, cancellationToken), form.Hours, currentUser.BanActor(), cancellationToken));
    }

    [HttpPost("{reportId:int}/close")]
    public Task<IActionResult> Close(int reportId, CancellationToken cancellationToken)
    {
        return Run(reportId, () => reportService.CloseVoteAsync(reportId, currentUser.BanActor(), cancellationToken));
    }

    [HttpPost("{reportId:int}/reopen")]
    public Task<IActionResult> Reopen(int reportId, CancellationToken cancellationToken)
    {
        return Run(reportId, () => reportService.ReopenVoteAsync(reportId, currentUser.BanActor(), cancellationToken));
    }

    [HttpPost("{reportId:int}/ban")]
    public Task<IActionResult> Ban(int reportId, BanReportDecisionForm form, CancellationToken cancellationToken)
    {
        return Run(reportId, async () => await reportService.BanAsync(reportId, await ProposalAsync(form, cancellationToken), form.Note, currentUser.BanActor(), cancellationToken));
    }

    [HttpPost("{reportId:int}/refuse")]
    public Task<IActionResult> Refuse(int reportId, string? reason, CancellationToken cancellationToken)
    {
        return Run(reportId, () => reportService.RefuseAsync(reportId, reason, currentUser.BanActor(), cancellationToken));
    }

    [HttpPost("{reportId:int}/votes/{voteId:int}/annul")]
    public Task<IActionResult> Annul(int reportId, int voteId, bool annulled, int page, CancellationToken cancellationToken)
    {
        return Run(reportId, () => voteService.AnnulAsync(reportId, voteId, annulled, currentUser.CommunityId, cancellationToken), BanReportUrls.Votes(reportId, page));
    }

    private Task<IActionResult> Run(int reportId, Func<Task> action, string? url = null)
    {
        return RunAsync<BanReportException>(action, () => Redirect(url ?? BanReportUrls.Details(reportId)));
    }

    private async Task<BanProposal> ProposalAsync(BanReportDecisionForm form, CancellationToken cancellationToken)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var scopes = form.Scopes.Join() & modules.AvailableBanScopes();

        if (!BanDurations.TryEndsAt(form.Duration, form.EndsAt, await siteClock.ZoneAsync(cancellationToken), clock.UtcNow, out var endsAt))
            throw new BanReportException(CoreConsts.BanReportEndMessage);

        var custom = form.Duration == AppConsts.BanCustomDuration;
        var minutes = endsAt == null || custom ? (int?)null : int.Parse(form.Duration!);

        return new BanProposal(scopes, minutes, custom ? endsAt : null, form.Reason);
    }
}
