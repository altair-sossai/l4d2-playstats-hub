using L4D2PlayStats.Hub.Core.Modules.Incidents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models.Incidents;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route(AppConsts.IncidentsAdminUrl)]
[RequireModule(HubModule.Incidents)]
public class IncidentsAdminController(
    IIncidentService incidentService,
    IClipViewService clipViewService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    ICurrentUser currentUser,
    IStringLocalizer<SharedResource> L) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, string? tab, int page = 1, CancellationToken cancellationToken = default)
    {
        var search = PlayerSearch.Of(q);
        var deaths = tab == AppConsts.IncidentsDeathsTab;

        return View(new IncidentsAdminModel
        {
            Damage = await incidentService.TeamDamagePageAsync(search, deaths ? 1 : page, AppConsts.IncidentsAdminPageSize, cancellationToken),
            Deaths = await incidentService.DeathsPageAsync(search, deaths ? page : 1, AppConsts.IncidentsAdminPageSize, cancellationToken),
            Settings = await settingsService.GetAsync<IncidentSettings>(cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken),
            Search = q?.Trim()
        });
    }

    [HttpGet("{incidentId:int}")]
    public async Task<IActionResult> Details(int incidentId, CancellationToken cancellationToken)
    {
        var incident = await incidentService.FindAsync(incidentId, cancellationToken);

        if (incident == null)
            return NotFound();

        return View(new IncidentPageModel(incident)
        {
            Video = incident.ClipId == null ? null : await clipViewService.VideoAsync(incident.ClipId.Value, cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        });
    }

    [HttpPost("settings")]
    public async Task<IActionResult> Settings(IncidentSettings settings, CancellationToken cancellationToken)
    {
        await settingsService.SaveAsync(settings, cancellationToken);
        Saved();

        return Redirect(AdminTabs.Url(AppConsts.IncidentsAdminUrl, AppConsts.IncidentsSettingsTab));
    }

    [HttpPost("{incidentId:int}/punish")]
    public async Task<IActionResult> Punish(int incidentId, CancellationToken cancellationToken)
    {
        var incident = await incidentService.FindAsync(incidentId, cancellationToken);

        if (incident == null)
            return NotFound();

        var reason = L[IncidentDisplay.Reason(incident.Kind)].Value;

        return Decided(incidentId, await incidentService.PunishAsync(incidentId, reason, currentUser.BanActor(), cancellationToken));
    }

    [HttpPost("{incidentId:int}/undo")]
    public async Task<IActionResult> Undo(int incidentId, string? reason, CancellationToken cancellationToken)
    {
        return Decided(incidentId, await incidentService.RevokeAsync(incidentId, reason, currentUser.BanActor(), cancellationToken));
    }

    private IActionResult Decided(int incidentId, bool done)
    {
        if (done)
            Saved();
        else
            Error(AppConsts.IncidentNotFoundMessage);

        return Redirect(IncidentUrls.Page(incidentId));
    }
}
