using L4D2PlayStats.Hub.Core.Modules.BanReports.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Community.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models.BanReports;
using L4D2PlayStats.Hub.Web.Models.Players;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Controllers;

[RequireModule(HubModule.BanRequests)]
[AutoValidateAntiforgeryToken]
public class BanReportsController(
    IBanReportService reportService,
    IBanReportVoteService voteService,
    IBanReportViewService viewService,
    ICommunityPlayerService communityPlayerService,
    IPlayerDirectoryService playerDirectoryService,
    ISiteClock siteClock,
    IStringLocalizer<SharedResource> localizer,
    ICurrentUser currentUser) : HubControllerBase
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        ViewBag.Bans = AppConsts.ActiveMenu;

        base.OnActionExecuting(context);
    }

    [HttpGet(AppConsts.BanReportsUrl)]
    public IActionResult Index(string? tab, string? player)
    {
        if (SteamIdParser.Parse(player) is { } communityId)
            return Redirect(BanReportUrls.Ask(communityId));

        return Redirect(BanReportUrls.Page(AdminTabs.Active(tab, AppConsts.BanReportsOpenTab, AppConsts.BanReportsClosedTab, AppConsts.BanReportsMineTab), 1));
    }

    [HttpGet(AppConsts.BanReportsUrl + "/{reportId:int}")]
    public async Task<IActionResult> Details(int reportId, CancellationToken cancellationToken = default)
    {
        var model = await viewService.PageAsync(reportId, cancellationToken);

        return model == null ? NotFound() : View(model);
    }

    [HttpGet(AppConsts.BanReportPlayersUrl)]
    [Authorize]
    public async Task<IActionResult> Players(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        var familiar = await communityPlayerService.FamiliarAsync(me, cancellationToken);
        var found = await playerDirectoryService.SearchAsync(q, page, familiar, cancellationToken);

        return Ok(new PlayerSearchPageResult(found, await siteClock.ZoneAsync(cancellationToken)));
    }

    [HttpGet(AppConsts.BanReportCheckUrl)]
    [Authorize]
    public async Task<IActionResult> Check(string? player, CancellationToken cancellationToken)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        var obstacle = await reportService.ObstacleAsync(me, SteamIdParser.Parse(player), cancellationToken);

        return Ok(new { obstacle = obstacle == null ? null : localizer[obstacle].Value });
    }

    [HttpGet(AppConsts.BanReportClipsUrl)]
    [Authorize]
    public async Task<IActionResult> Clips(string? player, int? clip, CancellationToken cancellationToken)
    {
        if (SteamIdParser.Parse(player) is not { } accusedId)
            return NoContent();

        var model = await viewService.ClipsAsync(accusedId, clip, cancellationToken);

        return model == null ? NoContent() : PartialView("_ClipChoices", model);
    }

    [HttpPost(AppConsts.BanReportsUrl)]
    [Authorize]
    public Task<IActionResult> Ask(BanReportForm form, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<BanReportException>(currentUser, me => reportService.AskAsync(me, currentUser.Name, SteamIdParser.Parse(form.CommunityId), form.Reason, form.ClipId, cancellationToken), () => Redirect(BanReportUrls.Page(AppConsts.BanReportsMineTab, 1)));
    }

    [HttpPost(AppConsts.BanReportsUrl + "/{reportId:int}/cancel")]
    [Authorize]
    public Task<IActionResult> Cancel(int reportId, string? returnUrl, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<BanReportException>(currentUser, me => reportService.CancelAsync(reportId, me, cancellationToken), () => Back(returnUrl, BanReportUrls.Page(AppConsts.BanReportsMineTab, 1)));
    }

    [HttpPost(AppConsts.BanReportsUrl + "/{reportId:int}/vote")]
    [Authorize]
    public Task<IActionResult> Vote(int reportId, bool inFavor, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<BanReportException>(currentUser, me => voteService.VoteAsync(reportId, me, inFavor, cancellationToken), () => Redirect(BanReportUrls.Details(reportId)));
    }
}
