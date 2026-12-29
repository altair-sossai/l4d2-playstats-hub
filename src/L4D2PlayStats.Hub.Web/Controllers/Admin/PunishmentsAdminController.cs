using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Enums;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Players;
using L4D2PlayStats.Hub.Web.Models.Punishments;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route("admin/punishments")]
[RequireModule(HubModule.Ranking)]
public class PunishmentsAdminController(
    IPunishmentService punishmentService,
    IPunishmentViewService punishmentViewService,
    ISettingsService settingsService,
    IMatchQuery matchQuery,
    IMatchQueryService matchQueryService,
    IPlayerDirectoryService playerDirectoryService,
    ISiteClock siteClock,
    IClock clock,
    ICurrentUser currentUser,
    IStringLocalizer<SharedResource> L) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? tab, int page = 1, int removedPage = 1, CancellationToken cancellationToken = default)
    {
        var search = PlayerSearch.Of(q);
        var inForce = new PunishmentListQuery(search, PunishmentListFilter.Active);
        var activePage = await punishmentViewService.PageAsync(await punishmentService.PageAsync(inForce, page, AppConsts.PunishmentsPageSize, cancellationToken), cancellationToken);
        var removedList = await punishmentViewService.PageAsync(await punishmentService.PageAsync(new PunishmentListQuery(search, PunishmentListFilter.Removed), removedPage, AppConsts.PunishmentsPageSize, cancellationToken), cancellationToken);
        var activeTab = AdminTabs.Active(tab, AppConsts.PunishmentsActiveTab, AppConsts.PunishmentsRemovedTab);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var ranking = await settingsService.GetAsync<RankingSettings>(cancellationToken);
        var term = q?.Trim();

        return View(new PunishmentsAdminModel
        {
            Active = activePage,
            Removed = removedList,
            ActivePoints = await punishmentService.PointsAsync(inForce, cancellationToken),
            Tab = activeTab,
            Search = term,
            ReturnUrl = PunishmentUrls.Admin(term, activeTab, activeTab == AppConsts.PunishmentsRemovedTab ? removedList.Number : activePage.Number),
            TimeZone = timeZone,
            Now = ChampionshipDates.Input(clock.UtcNow, timeZone),
            DefaultPoints = ranking.DefaultPunishment
        });
    }

    [HttpGet("matches")]
    public async Task<IActionResult> Matches(int page = 1, CancellationToken cancellationToken = default)
    {
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var matches = await matchQuery.SummariesAsync(new MatchFilter { Page = page, PageSize = AppConsts.PunishmentsMatchesPageSize }, cancellationToken);
        var now = clock.UtcNow;

        return Json(new
        {
            Page = matches.Number,
            matches.Total,
            matches.HasMore,
            Matches = matches.Items.Select(match => new
            {
                match.Id,
                Label = MatchDisplay.Label(match.Id, match.LastMapAt, match.Campaign, Score(match, MatchTeamCode.A), Score(match, MatchTeamCode.B), timeZone),
                Server = match.Server.Name,
                AppliesAt = ChampionshipDates.Input(match.LastMapAt < now ? match.LastMapAt : now, timeZone)
            })
        });
    }

    [HttpGet("matches/{id:int}/players")]
    public async Task<IActionResult> MatchPlayers(int id, string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        var match = await matchQueryService.FindAsync(id, cancellationToken);

        if (match == null)
            return NotFound();

        var found = await playerDirectoryService.SearchAsync(q, page, [.. match.Players.Select(player => player.CommunityId).Distinct()], cancellationToken);

        return Ok(new PlayerSearchPageResult(found, await siteClock.ZoneAsync(cancellationToken)));
    }

    [HttpPost("save")]
    public async Task<IActionResult> Save(PunishmentForm form, CancellationToken cancellationToken)
    {
        if (!await ValidAsync(form, cancellationToken))
            return Back(form.ReturnUrl, AppConsts.PunishmentsAdminUrl);

        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var reason = PunishmentReasons.IsPreset(form.ReasonChoice) ? L[form.ReasonChoice!].Value : form.Reason;
        var details = new PunishmentDetails(form.Points!.Value, reason, ChampionshipDates.ToUtc(form.AppliesAt, timeZone)!.Value, form.MatchId);

        var result = form.Id == null
            ? await punishmentService.AddAsync(SteamIdParser.Parse(form.CommunityId)!.Value, details, currentUser.CommunityId, cancellationToken)
            : await punishmentService.EditAsync(form.Id.Value, details, currentUser.CommunityId, cancellationToken);

        if (result == PunishmentSaveResult.Saved)
            TempData[AppConsts.PunishmentSavedTempData] = true;
        else
            Error(Message(result));

        return Back(form.ReturnUrl, AppConsts.PunishmentsAdminUrl);
    }

    [HttpPost("revoke")]
    public Task<IActionResult> Revoke(PunishmentRemoveForm form, CancellationToken cancellationToken)
    {
        return RemoveAsync(form, () => punishmentService.RevokeAsync(form.Id, form.Reason, currentUser.CommunityId, cancellationToken));
    }

    [HttpPost("hide")]
    public Task<IActionResult> Hide(PunishmentRemoveForm form, CancellationToken cancellationToken)
    {
        return RemoveAsync(form, () => punishmentService.HideAsync(form.Id, form.Reason, currentUser.CommunityId, cancellationToken));
    }

    [HttpPost("delete")]
    public Task<IActionResult> Delete(PunishmentRemoveForm form, CancellationToken cancellationToken)
    {
        return RemoveAsync(form, () => punishmentService.DeleteAsync(form.Id, cancellationToken));
    }

    private async Task<IActionResult> RemoveAsync(PunishmentRemoveForm form, Func<Task<bool>> remove)
    {
        if (await remove())
            TempData[AppConsts.PunishmentRemovedTempData] = true;
        else
            Error(AppConsts.PunishmentNotFoundMessage);

        return Back(form.ReturnUrl, AppConsts.PunishmentsAdminUrl);
    }

    private static int Score(MatchSummaryResult match, MatchTeamCode code)
    {
        return match.Teams.FirstOrDefault(team => team.Code == code)?.Score ?? 0;
    }

    private static string Message(PunishmentSaveResult result)
    {
        return result switch
        {
            PunishmentSaveResult.InvalidPlayer => AppConsts.InvalidSteamIdMessage,
            PunishmentSaveResult.InvalidPoints => AppConsts.PunishmentPointsInvalidMessage,
            PunishmentSaveResult.InvalidReason => AppConsts.PunishmentReasonRequiredMessage,
            PunishmentSaveResult.InvalidDate => AppConsts.PunishmentDateInvalidMessage,
            PunishmentSaveResult.InvalidMatch => AppConsts.PunishmentMatchInvalidMessage,
            _ => AppConsts.PunishmentNotFoundMessage
        };
    }
}
