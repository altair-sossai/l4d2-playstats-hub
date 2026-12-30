using L4D2PlayStats.Hub.Core.Modules.Rules.Settings;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route(AppConsts.RulesAdminUrl)]
[RequireModule(HubModule.Rules)]
public class RulesAdminController(ISettingsService settingsService) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        return View(await settingsService.GetAsync<RulesSettings>(cancellationToken));
    }

    [HttpPost("")]
    public async Task<IActionResult> Save(RulesSettings settings, CancellationToken cancellationToken)
    {
        await settingsService.SaveAsync(settings, cancellationToken);
        Saved();

        return Redirect(AppConsts.RulesAdminUrl);
    }
}
