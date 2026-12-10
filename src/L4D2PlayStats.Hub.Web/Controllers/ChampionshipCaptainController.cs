using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Championships.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Championships;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web.Controllers;

[Authorize]
[RequireModule(HubModule.Championships)]
[AutoValidateAntiforgeryToken]
[Route(AppConsts.ChampionshipsUrl + "/{slug}/" + AppConsts.ChampionshipCaptainPath)]
public class ChampionshipCaptainController(
    IChampionshipLoadService loadService,
    IChampionshipViewService viewService,
    IChampionshipCaptainService captainService,
    IChampionshipIdentityService identityService,
    IChampionshipDraftService draftService,
    IChampionshipSeriesService seriesService,
    IChampionshipScheduleService scheduleService,
    IChampionshipFlagService flagService,
    IActionPauseService pauseService,
    ISiteClock siteClock,
    IClock clock,
    ICurrentUser currentUser) : HubControllerBase
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        ViewBag.Championships = AppConsts.ActiveMenu;

        base.OnActionExecuting(context);
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(string slug, int freePage = 1, CancellationToken cancellationToken = default)
    {
        var (championship, team) = await FindAsync(slug, cancellationToken);

        if (championship == null || team == null)
            return NotFound();

        var page = await viewService.PageAsync(championship, AppConsts.ChampionshipCaptainPath, null, cancellationToken);

        return View(new ChampionshipCaptainModel
        {
            Page = page,
            Team = team,
            Captain = team.CaptainCommunityId == Me,
            Checklist = CaptainChecklist.Of(championship, team, clock.UtcNow),
            Board = Board(page, team, freePage)
        });
    }

    [HttpGet(AppConsts.ChampionshipDraftBoardPath)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> DraftBoard(string slug, int freePage = 1, CancellationToken cancellationToken = default)
    {
        var (championship, team) = await FindAsync(slug, cancellationToken);

        if (championship == null || team == null)
            return NotFound();

        var page = await viewService.PageAsync(championship, AppConsts.ChampionshipCaptainPath, null, cancellationToken);

        return PartialView("~/Views/Championships/_DraftBoard.cshtml", Board(page, team, freePage));
    }

    private static ChampionshipDraftBoardModel Board(ChampionshipPageModel page, ChampionshipTeam team, int freePage)
    {
        var url = ChampionshipUrls.Captain(page.Championship.Slug);

        return ChampionshipDraftBoardModel.Create(page, team, freePage, number => AdminListUrls.TabPage(url, AppConsts.ChampionshipCaptainDraftTab, AppConsts.ChampionshipFreePageQuery, number), $"{url}/draft/pick");
    }

    [HttpPost("identity")]
    [RequestSizeLimit(AppConsts.ChampionshipIdentityRequestMaxBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = AppConsts.ChampionshipIdentityRequestMaxBytes)]
    public async Task<IActionResult> Identity(string slug, string? name, string? tag, IFormFile? flag, CancellationToken cancellationToken)
    {
        return await Act(slug, AppConsts.ChampionshipCaptainTeamTab, team => flagService.ApplyAsync(team.ChampionshipId, flag, saved => identityService.ProposeAsync(team.Id, Me, name, tag, saved, cancellationToken), cancellationToken));
    }

    [HttpPost("identity/cancel")]
    public Task<IActionResult> CancelIdentity(string slug, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainTeamTab, async team => flagService.Delete(team.ChampionshipId, await identityService.CancelAsync(team.Id, Me, cancellationToken)));
    }

    [HttpPost("flag/remove")]
    public Task<IActionResult> RemoveFlag(string slug, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainTeamTab, async team => flagService.Delete(team.ChampionshipId, await identityService.RemoveFlagAsync(team.Id, Me, true, cancellationToken)));
    }

    [HttpPost("vice")]
    public Task<IActionResult> Vice(string slug, long? communityId, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainTeamTab, team => captainService.SetViceAsync(team.Id, Me, communityId is > 0 ? communityId : null, cancellationToken));
    }

    [HttpPost("draft/pick")]
    public Task<IActionResult> Pick(string slug, long communityId, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainDraftTab, team => draftService.CaptainPickAsync(team.ChampionshipId, communityId, Me, cancellationToken));
    }

    [HttpPost("series/{seriesId:int}/veto")]
    public Task<IActionResult> Veto(string slug, int seriesId, int campaignId, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainSeriesTab, _ => seriesService.VetoAsync(seriesId, campaignId, Me, cancellationToken));
    }

    [HttpPost("series/{seriesId:int}/games/{gameId:int}/pick")]
    public Task<IActionResult> Campaign(string slug, int seriesId, int gameId, int campaignId, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainSeriesTab, _ => seriesService.PickAsync(gameId, campaignId, Me, cancellationToken));
    }

    [HttpPost("series/{seriesId:int}/proposals")]
    public async Task<IActionResult> Propose(string slug, int seriesId, string? date, CancellationToken cancellationToken)
    {
        var utc = ChampionshipDates.ToUtc(date, await siteClock.ZoneAsync(cancellationToken));

        return await Act(slug, AppConsts.ChampionshipCaptainSeriesTab, _ => utc == null
            ? throw new ChampionshipException("Choose a date in the future.")
            : scheduleService.ProposeAsync(seriesId, utc.Value, Me, cancellationToken));
    }

    [HttpPost("series/{seriesId:int}/proposals/{proposalId:int}/answer")]
    public Task<IActionResult> Answer(string slug, int seriesId, int proposalId, bool accept, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainSeriesTab, _ => scheduleService.AnswerAsync(proposalId, accept, Me, cancellationToken));
    }

    [HttpPost("series/{seriesId:int}/proposals/{proposalId:int}/delete")]
    public Task<IActionResult> DeleteProposal(string slug, int seriesId, int proposalId, CancellationToken cancellationToken)
    {
        return Act(slug, AppConsts.ChampionshipCaptainSeriesTab, _ => scheduleService.DeleteAsync(proposalId, Me, false, cancellationToken));
    }

    private long Me => currentUser.CommunityId ?? 0;

    private async Task<(Championship? Championship, ChampionshipTeam? Team)> FindAsync(string slug, CancellationToken cancellationToken)
    {
        var championship = await loadService.LoadBySlugAsync(slug, cancellationToken);

        if (championship == null || !championship.IsPublic || championship.IsOver || currentUser.CommunityId == null)
            return (null, null);

        return (championship, championship.Teams.FirstOrDefault(team => team.IsLeader(currentUser.CommunityId.Value)));
    }

    private async Task ActAsync(Championship championship, ChampionshipTeam team, Func<ChampionshipTeam, Task> action)
    {
        if (championship.CaptainsPaused || await pauseService.IsPausedAsync(SiteAction.ChampionshipCaptains, HttpContext.RequestAborted))
            throw new ChampionshipException(CoreConsts.CaptainsPausedMessage);

        await action(team);
    }

    private async Task<IActionResult> Act(string slug, string tab, Func<ChampionshipTeam, Task> action)
    {
        var (championship, team) = await FindAsync(slug, HttpContext.RequestAborted);

        if (championship == null || team == null)
            return NotFound();

        var back = AdminTabs.Active(Request.HasFormContentType ? Request.Form[AppConsts.AdminTabQuery].ToString() : null, tab, AppConsts.ChampionshipCaptainTasksTab, AppConsts.ChampionshipCaptainTeamTab, AppConsts.ChampionshipCaptainDraftTab, AppConsts.ChampionshipCaptainSeriesTab);

        return await RunAsync<ChampionshipException>(() => ActAsync(championship, team, action), () => Redirect(AdminTabs.Url(ChampionshipUrls.Captain(championship.Slug), back)));
    }
}
