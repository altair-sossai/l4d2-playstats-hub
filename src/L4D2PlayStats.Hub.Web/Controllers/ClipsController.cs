using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace L4D2PlayStats.Hub.Web.Controllers;

[AutoValidateAntiforgeryToken]
[RequireModule(HubModule.Clips)]
[Route(AppConsts.ClipsUrl)]
public class ClipsController(IClipService clipService, ISettingsService settingsService, ISiteClock siteClock, IClock clock, ICurrentUser currentUser) : HubControllerBase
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
        var clip = await clipService.FindAsync(clipId, cancellationToken);

        if (clip == null)
            return NotFound();

        var mine = currentUser.ItIsMe(clip.CommunityId);

        if (!mine && !(clip.Published && clip.Prepared) && !await currentUser.IsAdministratorAsync())
            return NotFound();

        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);
        var broadcast = await settingsService.GetAsync<BroadcastSettings>(cancellationToken);

        return View(new ClipPageModel(clip, settings, broadcast.PositionAdjustmentInSeconds, clock.UtcNow)
        {
            Mine = mine,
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
