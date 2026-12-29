using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Models;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.YouTube;
using L4D2PlayStats.Hub.Web.Models.Servers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[BroadcastProgramAuthorize]
[EnableRateLimiting(AppConsts.BroadcastApiPolicy)]
public class BroadcastProgramApiController(YouTubeTokenClient youTubeTokenClient, IGameServerPresence presence, IBroadcastService broadcastService, ILogger<BroadcastProgramApiController> logger) : ApiControllerBase
{
    [HttpGet(AppConsts.BroadcastSettingsApiRoute)]
    public IActionResult Settings()
    {
        return Ok(new BroadcastSettingsResult(HttpContext.GameServer()));
    }

    [HttpPost(AppConsts.BroadcastYouTubeTokenApiRoute)]
    public async Task<IActionResult> YouTubeToken(CancellationToken cancellationToken)
    {
        var answer = await youTubeTokenClient.AccessTokenAsync(cancellationToken);

        if (answer.Status == YouTubeTokenStatus.NotConfigured)
            return Conflict(new { error = answer.Status.ToString() });

        if (answer.AccessToken == null)
            return StatusCode(StatusCodes.Status502BadGateway, new { error = answer.Status.ToString() });

        var server = HttpContext.GameServer();

        logger.LogInformation("Access to the YouTube channel given to the broadcast program of the server {Server} at {Address}", server.PublicId, HttpContext.Connection.RemoteIpAddress);

        Response.Headers.CacheControl = AppConsts.SecretPageCacheControl;

        var result = new YouTubeTokenResult
        {
            AccessToken = answer.AccessToken,
            ExpiresInSeconds = answer.ExpiresInSeconds
        };

        return Ok(result);
    }

    [HttpPut(AppConsts.BroadcastOnAirApiRoute)]
    public async Task<IActionResult> OnAir([FromBody] BroadcastOnAirCommand command, CancellationToken cancellationToken)
    {
        if (await InvalidAsync(command, cancellationToken) is { } invalid)
            return invalid;

        var server = HttpContext.GameServer();

        // A private broadcast plays for nobody on the site, so its video is not kept.
        if (server.BroadcastPrivacy == BroadcastPrivacy.Private)
            return NoContent();

        presence.BroadcastOnAir(server.Id, command.VideoId!);

        if (command is { CapturedAt: { } capturedAt, PositionInSeconds: { } position })
            await broadcastService.RecordAsync(server, command.VideoId!, new BroadcastPosition(capturedAt.UtcDateTime, position), cancellationToken);

        return NoContent();
    }

    [HttpDelete(AppConsts.BroadcastOnAirApiRoute)]
    public IActionResult OffAir()
    {
        var server = HttpContext.GameServer();

        presence.BroadcastOffAir(server.Id);

        return NoContent();
    }
}
