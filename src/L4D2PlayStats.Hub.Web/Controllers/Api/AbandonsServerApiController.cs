using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.Localization;
using L4D2PlayStats.Hub.Web.Models.Abandons;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[Route(AppConsts.AbandonsApiRoute)]
[RequireModule(HubModule.Abandons)]
[GameServerAuthorize]
public class AbandonsServerApiController(IAbandonService abandonService, ISettingsService settingsService, IStringLocalizer<SharedResource> L) : ApiControllerBase
{
    [HttpGet("settings")]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken)
    {
        var settings = await settingsService.GetAsync<AbandonSettings>(cancellationToken);

        return Ok(new AbandonServerSettings(settings));
    }

    [HttpPost("")]
    public async Task<IActionResult> Post([FromBody] AbandonServerCommand command, CancellationToken cancellationToken)
    {
        if (await InvalidAsync(command, cancellationToken) is { } invalid)
            return invalid;

        SteamIds.TryParse(command.CommunityId, out var communityId);

        var kind = command.Kind!.Value;
        var report = new AbandonReport
        {
            CommunityId = communityId,
            Name = command.Name,
            Map = command.Map,
            Kind = kind,
            SecondsAgo = command.SecondsAgo,
            Reason = L[AbandonDisplay.Reason(kind)].Value
        };

        var result = await abandonService.ReportAsync(HttpContext.GameServer(), report, cancellationToken);

        return Ok(new AbandonServerResult(result));
    }
}
