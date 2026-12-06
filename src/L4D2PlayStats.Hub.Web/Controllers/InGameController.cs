using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class InGameController : Controller
{
    [HttpGet(AppConsts.InGameCommandsPath)]
    public IActionResult Commands()
    {
        return RedirectPermanent(AppConsts.CommandsUrl + Request.QueryString);
    }

    [HttpGet(AppConsts.InGamePath)]
    [HttpGet($"{AppConsts.InGamePath}/{{**page}}")]
    public IActionResult Index()
    {
        return RedirectPermanent("/" + Request.QueryString);
    }
}
