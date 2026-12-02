using L4D2PlayStats.Hub.Core.Modules.Patents.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Ranking;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers;

[RequireModule(HubModule.Ranking)]
public class PatentsController(IPatentQuery patentQuery) : Controller
{
    [HttpGet("/patents")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewBag.Patent = AppConsts.ActiveMenu;

        return View(new PatentModel { Scale = await patentQuery.ScaleAsync(cancellationToken) });
    }
}
