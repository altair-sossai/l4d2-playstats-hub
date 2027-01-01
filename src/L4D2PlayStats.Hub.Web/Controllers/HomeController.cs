using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models.Players;
using L4D2PlayStats.Hub.Web.Models.Ranking;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Controllers;

public class HomeController(
    ISettingsService settingsService,
    IRankingQuery rankingQuery,
    IRankingHistoryService rankingHistoryService,
    IStringLocalizer<SharedResource> localizer) : Controller
{
    [HttpGet("/")]
    [OutputCache(PolicyName = AppConsts.PageCachePolicy)]
    public async Task<IActionResult> Index(int? season = null, int? year = null, string? period = null, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        if (!modules.IsEnabled(HubModule.Ranking))
            return View("Welcome");

        ViewBag.Home = AppConsts.ActiveMenu;

        var board = await rankingQuery.BoardAsync(season, year, PeriodIds.IsAllTime(period), cancellationToken);
        if (board == null)
            return NotFound();

        var selected = new PlayerPeriodModel(board.Period);

        return View(new HomeModel
        {
            Ranking = [.. board.Players.Select(player => new RankingModel(localizer, player))],
            NextResetIn = board.NextResetInDays,
            Period = selected,
            LastSeason = selected.IsCurrent ? await rankingHistoryService.LastAsync(cancellationToken) : null
        });
    }

    [HttpGet(AppConsts.SeasonResultUrl + "/{periodId}")]
    [RequireModule(HubModule.Ranking)]
    [OutputCache(PolicyName = AppConsts.PageCachePolicy)]
    public async Task<IActionResult> Season(string periodId, CancellationToken cancellationToken)
    {
        ViewBag.Home = AppConsts.ActiveMenu;

        var result = await rankingHistoryService.FinishedSeasonAsync(periodId, cancellationToken);

        return result == null ? NotFound() : View(result);
    }
}
