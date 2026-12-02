using System.Globalization;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Models;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Queries.Contracts;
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
[ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests, AppConsts.PublicApiProblemContentType)]
public abstract class V1ControllerBase : ControllerBase
{
    protected ObjectResult NotFoundProblem(string detail)
    {
        return Problem(detail, statusCode: StatusCodes.Status404NotFound);
    }

    protected ActionResult<T> OkOrNotFound<T>(T? value, string detail) where T : class
    {
        if (value == null)
            return NotFoundProblem(detail);

        return Ok(value);
    }

    protected ActionResult InvalidProblem(string parameter, string message)
    {
        ModelState.AddModelError(parameter, message);

        return ValidationProblem(ModelState);
    }

    protected ActionResult InvalidProblem()
    {
        return ValidationProblem(ModelState);
    }

    protected bool TryCommunityId(string value, string parameter, out long communityId)
    {
        if (SteamIds.TryParse(value, out communityId))
            return true;

        ModelState.AddModelError(parameter, string.Format(CultureInfo.InvariantCulture, AppConsts.PublicApiCommunityIdMessage, parameter));

        return false;
    }

    protected bool TryOptionalCommunityId(string? value, string parameter, out long? communityId)
    {
        communityId = null;

        if (value == null)
            return true;

        if (!TryCommunityId(value, parameter, out var parsed))
            return false;

        communityId = parsed;

        return true;
    }

    protected static Task<RankingPeriodSelection?> PeriodAsync(IRankingQuery rankingQuery, PeriodParameters period, CancellationToken cancellationToken)
    {
        return rankingQuery.PeriodAsync(period.Season, period.Year, period.IsAllTime(), cancellationToken);
    }

    protected ObjectResult PeriodNotFound()
    {
        return NotFoundProblem(AppConsts.PublicApiPeriodNotFoundMessage);
    }

    protected static PageResult<T> Paged<T>(Page<T> page)
    {
        return PageResult<T>.From(page);
    }
}
