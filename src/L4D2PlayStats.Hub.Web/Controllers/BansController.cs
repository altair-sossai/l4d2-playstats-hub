using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Bans;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers;

[RequireModule(HubModule.Bans)]
public class BansController(IBanViewService banViewService, IBanReportViewService reportViewService, ISettingsService settingsService, ISiteClock siteClock) : Controller
{
    [HttpGet(AppConsts.BansUrl)]
    public async Task<IActionResult> Index(string? q, string? tab, string? player, int? clip, bool ask = false, int page = 1, int openPage = 1, int closedPage = 1, int minePage = 1, CancellationToken cancellationToken = default)
    {
        ViewBag.Bans = AppConsts.ActiveMenu;

        var bans = await banViewService.PageAsync(q, page, cancellationToken);
        var mine = await banViewService.MineAsync(cancellationToken);

        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var requests = modules.IsEnabled(HubModule.BanRequests) ? await reportViewService.IndexAsync(ask, SteamIdParser.Parse(player), clip, openPage, closedPage, minePage, cancellationToken) : null;

        return View(new BansIndexModel(bans, mine, q?.Trim(), await siteClock.ZoneAsync(cancellationToken), requests, tab));
    }

    [HttpGet(AppConsts.BansUrl + "/{banId:int}")]
    public async Task<IActionResult> Details(int banId, CancellationToken cancellationToken)
    {
        ViewBag.Bans = AppConsts.ActiveMenu;

        var story = await banViewService.StoryAsync(banId, cancellationToken);

        return story == null ? NotFound() : View(story);
    }
}
