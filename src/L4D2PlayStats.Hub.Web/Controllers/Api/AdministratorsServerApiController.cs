using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Administrators;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[Route(AppConsts.AdministratorsApiRoute)]
[RequireModule(HubModule.ServerAdministrators)]
[GameServerAuthorize]
public class AdministratorsServerApiController(IAdministratorService administratorService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        return Ok(new ServerAdministratorsResult(await administratorService.ServerAdministratorsAsync(cancellationToken)));
    }
}
