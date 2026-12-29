using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Clips;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route(AppConsts.ClipsAdminUrl)]
[RequireModule(HubModule.Clips)]
public class ClipsAdminController(IClipService clipService, ISettingsService settingsService, ISiteClock siteClock) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        var clips = await clipService.PageAsync(PlayerSearch.Of(q), page, AppConsts.ClipsAdminPageSize, cancellationToken);

        return View(new ClipsAdminModel
        {
            Clips = clips,
            Settings = await settingsService.GetAsync<ClipSettings>(cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken),
            Search = q?.Trim(),
            ReturnUrl = Request.Path + Request.QueryString
        });
    }

    [HttpPost("settings")]
    public async Task<IActionResult> Settings(ClipSettings settings, CancellationToken cancellationToken)
    {
        await settingsService.SaveAsync(settings, cancellationToken);
        Saved();

        return Redirect(AdminTabs.Url(AppConsts.ClipsAdminUrl, AppConsts.ClipsSettingsTab));
    }

    [HttpPost("{clipId:int}/remove")]
    public Task<IActionResult> Remove(int clipId, string? reason, string? returnUrl, CancellationToken cancellationToken)
    {
        return RunAsync<ClipException>(() => clipService.RemoveAsync(clipId, reason, cancellationToken), () => Back(returnUrl, AppConsts.ClipsAdminUrl));
    }
}
