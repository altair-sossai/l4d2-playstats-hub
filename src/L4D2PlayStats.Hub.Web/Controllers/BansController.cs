using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Bans;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers;

[RequireModule(HubModule.Bans)]
public class BansController(IBanService banService, ISiteClock siteClock, ICurrentUser currentUser) : Controller
{
    [HttpGet(AppConsts.BansUrl)]
    public async Task<IActionResult> Index(string? q, int page = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.Bans = AppConsts.ActiveMenu;

        var bans = await banService.PageAsync(new BanListQuery(PlayerSearch.Of(q), BanListFilter.Active, BanScopes.Servers), page, AppConsts.BansPublicPageSize, cancellationToken);
        var mine = currentUser.CommunityId is { } me ? await banService.ActiveListAsync(me, cancellationToken) : [];

        return View(new BansIndexModel(new PagedListModel<Ban>(bans), mine, q?.Trim(), await siteClock.ZoneAsync(cancellationToken)));
    }
}
