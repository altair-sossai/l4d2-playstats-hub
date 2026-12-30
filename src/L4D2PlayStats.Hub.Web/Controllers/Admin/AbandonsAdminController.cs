using L4D2PlayStats.Hub.Core.Modules.Abandons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Abandons;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route(AppConsts.AbandonsAdminUrl)]
[RequireModule(HubModule.Abandons)]
public class AbandonsAdminController(IAbandonService abandonService, ISettingsService settingsService, ISiteClock siteClock, ICurrentUser currentUser) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        return View(new AbandonsAdminModel
        {
            Abandons = await abandonService.PageAsync(PlayerSearch.Of(q), page, AppConsts.AbandonsAdminPageSize, cancellationToken),
            Settings = await settingsService.GetAsync<AbandonSettings>(cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken),
            Search = q?.Trim(),
            ReturnUrl = Request.Path + Request.QueryString
        });
    }

    [HttpPost("settings")]
    public async Task<IActionResult> Settings(AbandonSettings settings, CancellationToken cancellationToken)
    {
        await settingsService.SaveAsync(settings, cancellationToken);
        Saved();

        return Redirect(AdminTabs.Url(AppConsts.AbandonsAdminUrl, AppConsts.AbandonsSettingsTab));
    }

    [HttpPost("{abandonId:int}/undo")]
    public async Task<IActionResult> Undo(int abandonId, string? reason, string? returnUrl, CancellationToken cancellationToken)
    {
        if (await abandonService.RevokeAsync(abandonId, reason, new BanActor(currentUser.CommunityId, currentUser.Name), cancellationToken))
            Saved();
        else
            Error(AppConsts.AbandonNotFoundMessage);

        return Back(returnUrl, AppConsts.AbandonsAdminUrl);
    }
}
