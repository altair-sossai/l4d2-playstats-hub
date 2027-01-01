using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;
using L4D2PlayStats.Hub.Core.Modules.Rules.Settings;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Rules;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers;

[Route(AppConsts.RulesUrl)]
[RequireModule(HubModule.Rules)]
public class RulesController(ISettingsService settingsService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.Rules = AppConsts.ActiveMenu;

        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var rules = await settingsService.GetAsync<RulesSettings>(cancellationToken);
        var ranking = await settingsService.GetAsync<RankingSettings>(cancellationToken);

        return View(new RulesPageModel
        {
            Text = rules.For(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName),
            Abandons = modules.IsEnabled(HubModule.Abandons) ? await settingsService.GetAsync<AbandonSettings>(cancellationToken) : null,
            Incidents = modules.IsEnabled(HubModule.Incidents) ? await settingsService.GetAsync<IncidentSettings>(cancellationToken) : null,
            RageQuitPoints = ranking.RageQuit
        });
    }
}
