using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Infrastructure.YouTube;
using L4D2PlayStats.Hub.Web.Models.Servers;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[BroadcastProgramAuthorize]
public class BroadcastProgramApiController(YouTubeTokenClient youTubeTokenClient) : ApiControllerBase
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

        var result = new YouTubeTokenResult
        {
            AccessToken = answer.AccessToken,
            ExpiresInSeconds = answer.ExpiresInSeconds
        };

        return Ok(result);
    }
}
