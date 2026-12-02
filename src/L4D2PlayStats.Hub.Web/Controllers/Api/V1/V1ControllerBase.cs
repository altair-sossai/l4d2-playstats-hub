using System.Globalization;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Web.Models.Api.V1;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace L4D2PlayStats.Hub.Web.Controllers.Api.V1;

[ApiController]
[Route(AppConsts.PublicApiRoute)]
[EnableCors(AppConsts.PublicApiPolicy)]
[EnableRateLimiting(AppConsts.PublicApiPolicy)]
[OutputCache(PolicyName = AppConsts.PublicApiPolicy)]
[ResponseCache(Duration = AppConsts.PublicApiCacheInSeconds, Location = ResponseCacheLocation.Any)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, AppConsts.PublicApiProblemContentType)]
public abstract class V1ControllerBase : ControllerBase
{
    protected ObjectResult NotFoundProblem(string detail)
    {
        return Problem(detail, statusCode: StatusCodes.Status404NotFound);
    }

    protected ActionResult InvalidProblem(string parameter, string message)
    {
        ModelState.AddModelError(parameter, message);

        return ValidationProblem(ModelState);
    }

    protected static bool TryCommunityId(string value, out long communityId)
    {
        return long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out communityId) && SteamIds.IsValid(communityId);
    }

    protected static string InvalidCommunityId(string parameter)
    {
        return string.Format(CultureInfo.InvariantCulture, AppConsts.PublicApiCommunityIdMessage, parameter);
    }

    protected static PageResult<T> Paged<T>(Page<T> page)
    {
        return PageResult<T>.From(page);
    }
}
