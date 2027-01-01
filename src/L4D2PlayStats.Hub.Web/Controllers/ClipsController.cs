using L4D2PlayStats.Hub.Core.Modules.BanReports.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Clips;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace L4D2PlayStats.Hub.Web.Controllers;

[AutoValidateAntiforgeryToken]
[RequireModule(HubModule.Clips)]
[Route(AppConsts.ClipsUrl)]
public class ClipsController(IClipService clipService, IClipViewService viewService, IBanReportClipQuery banReportClipQuery, ISettingsService settingsService, ISiteClock siteClock, ICurrentUser currentUser) : HubControllerBase
{
    [HttpGet("")]
    [OutputCache(PolicyName = AppConsts.PageCachePolicy, Tags = [AppConsts.ContentCacheTag])]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.Clips = AppConsts.ActiveMenu;

        var clips = await clipService.PublishedPageAsync(PlayerSearch.Of(q), page, AppConsts.ClipsPageSize, cancellationToken);

        return View(new ClipsModel
        {
            Clips = clips,
            TimeZone = await siteClock.ZoneAsync(cancellationToken),
            Search = q?.Trim()
        });
    }

    [Authorize]
    [HttpGet(AppConsts.ClipsMineRoute)]
    public async Task<IActionResult> Mine(int page = 1, CancellationToken cancellationToken = default)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        var clips = await clipService.OfPlayerAsync(me, page, AppConsts.ClipsPageSize, cancellationToken);

        return View(new ClipsModel
        {
            Clips = clips,
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        });
    }

    [HttpGet("{clipId:int}")]
    [OutputCache(PolicyName = AppConsts.PageCachePolicy, Tags = [AppConsts.ContentCacheTag])]
    public async Task<IActionResult> Details(int clipId, CancellationToken cancellationToken)
    {
        var player = await viewService.VideoAsync(clipId, cancellationToken);

        if (player == null)
            return NotFound();

        var clip = player.Clip;
        var mine = currentUser.ItIsMe(clip.CommunityId) && !clip.Automatic;

        if (!mine && !(clip.Published && clip.Prepared) && !await currentUser.IsAdministratorAsync() && !await banReportClipQuery.IsPublicAsync(clipId, cancellationToken))
            return NotFound();

        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var asks = modules.IsEnabled(HubModule.BanRequests) && currentUser.CommunityId != null && (mine || clip.Published) && clip.Prepared && player.Cut != null;

        return View(new ClipPageModel(player, settings)
        {
            Mine = mine,
            BanReportId = mine ? await banReportClipQuery.HoldingAsync(clipId, clip.CommunityId, cancellationToken) : null,
            Accusable = asks ? [.. clip.Players.Where(item => !currentUser.ItIsMe(item.CommunityId))] : [],
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        });
    }

    [Authorize]
    [HttpPost("{clipId:int}")]
    public Task<IActionResult> Update(int clipId, ClipEdit edit, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<ClipException>(currentUser, me => clipService.UpdateAsync(clipId, me, edit, cancellationToken), () => Redirect(ClipUrls.Page(clipId)));
    }

    [Authorize]
    [HttpPost("{clipId:int}/delete")]
    public Task<IActionResult> Delete(int clipId, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<ClipException>(currentUser, me => clipService.DeleteAsync(clipId, me, cancellationToken), () => Redirect(AppConsts.ClipsMineUrl));
    }
}
