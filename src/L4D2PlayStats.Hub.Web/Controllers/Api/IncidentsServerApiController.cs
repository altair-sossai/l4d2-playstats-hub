using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models.Incidents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[Route(AppConsts.IncidentsApiRoute)]
[RequireModule(HubModule.Incidents)]
[GameServerAuthorize]
public class IncidentsServerApiController(IIncidentService incidentService, ISettingsService settingsService, IStringLocalizer<SharedResource> L) : ApiControllerBase
{
    [HttpGet("settings")]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken)
    {
        var settings = await settingsService.GetAsync<IncidentSettings>(cancellationToken);

        return Ok(new IncidentServerSettings(settings));
    }

    [HttpPost("")]
    [RequestSizeLimit(AppConsts.IncidentMaxRequestBytes)]
    public async Task<IActionResult> Post([FromBody] IncidentServerCommand command, CancellationToken cancellationToken)
    {
        if (await InvalidAsync(command, cancellationToken) is { } invalid)
            return invalid;

        SteamIds.TryParse(command.CommunityId, out var communityId);

        var kind = command.Kind!.Value;

        var report = new IncidentReport
        {
            CommunityId = communityId,
            Name = command.Name,
            Map = command.Map,
            Kind = kind,
            SecondsAgo = command.SecondsAgo,
            Details = command.Details!,
            Reason = L[IncidentDisplay.Reason(kind)].Value
        };

        var result = await incidentService.ReportAsync(HttpContext.GameServer(), report, cancellationToken);
        var clips = await settingsService.GetAsync<ClipSettings>(cancellationToken);

        return Ok(new IncidentServerResult(result, clips));
    }
}
