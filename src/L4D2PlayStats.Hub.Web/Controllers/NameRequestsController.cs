using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Players.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Players;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
[Route(AppConsts.NameRequestsUrl)]
public class NameRequestsController(INameRequestService nameRequestService, IPlayerNameService playerNameService, ISiteClock siteClock, ICurrentUser currentUser) : HubControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        var requests = await nameRequestService.PageAsync(me, page, AppConsts.NameRequestsPageSize, cancellationToken);
        var name = await playerNameService.KnownNameAsync(me, cancellationToken) ?? currentUser.Name ?? me.ToString();

        return View(new NameRequestsModel(new PagedListModel<NameRequest>(requests), name, await nameRequestService.IsPendingAsync(me, cancellationToken), await siteClock.ZoneAsync(cancellationToken)));
    }

    [HttpPost("")]
    public async Task<IActionResult> Ask(string? name, CancellationToken cancellationToken)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        return await RunAsync<NameRequestException>(() => nameRequestService.AskAsync(me, name, cancellationToken), () => Redirect(AppConsts.NameRequestsUrl));
    }

    [HttpPost("{requestId:int}/cancel")]
    public async Task<IActionResult> Cancel(int requestId, string? returnUrl, CancellationToken cancellationToken)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        return await RunAsync<NameRequestException>(() => nameRequestService.CancelAsync(requestId, me, cancellationToken), () => Back(returnUrl, AppConsts.NameRequestsUrl));
    }
}
