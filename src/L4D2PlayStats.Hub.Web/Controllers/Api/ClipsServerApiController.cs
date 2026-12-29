using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Clips;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[Route(AppConsts.ClipsApiRoute)]
[RequireModule(HubModule.Clips)]
[GameServerAuthorize]
public class ClipsServerApiController(IClipService clipService, ISettingsService settingsService) : ApiControllerBase
{
    [HttpPost("")]
    public async Task<IActionResult> Post([FromBody] ClipServerCommand command, CancellationToken cancellationToken)
    {
        if (await InvalidAsync(command, cancellationToken) is { } invalid)
            return invalid;

        SteamIds.TryParse(command.CommunityId, out var communityId);

        var request = new ClipCommand
        {
            CommunityId = communityId,
            Name = command.Name,
            Team = command.Team,
            Description = command.Description
        };

        var result = await clipService.RequestAsync(HttpContext.GameServer(), request, cancellationToken);
        var settings = await settingsService.GetAsync<ClipSettings>(cancellationToken);

        return Ok(new ClipServerResult(result, settings));
    }

    [HttpPut("{clipId:int}/camera")]
    public async Task<IActionResult> Camera(int clipId, [FromBody] ClipCameraCommand command, CancellationToken cancellationToken)
    {
        var stretches = new List<CameraStretch>();

        foreach (var stretch in command.Stretches ?? [])
            if (SteamIds.TryParse(stretch.CommunityId, out var communityId))
                stretches.Add(new CameraStretch(communityId, stretch.From, stretch.To));

        return await clipService.SetCameraAsync(HttpContext.GameServer(), clipId, stretches, cancellationToken) ? NoContent() : NotFound();
    }
}
