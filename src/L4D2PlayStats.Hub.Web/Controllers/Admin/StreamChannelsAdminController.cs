using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Streams.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Streams;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[Route(AppConsts.StreamChannelsAdminUrl)]
[RequireModule(HubModule.StreamChannels)]
public class StreamChannelsAdminController(IStreamChannelService streamChannelService, ISiteClock siteClock, ICurrentUser currentUser) : AdminControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(string? q, int page = 1, int requestsPage = 1, CancellationToken cancellationToken = default)
    {
        var search = PlayerSearch.Of(q);
        var requests = await streamChannelService.PageAsync(new StreamChannelsQuery(search, true), requestsPage, AppConsts.StreamChannelsPageSize, cancellationToken);
        var channels = await streamChannelService.PageAsync(new StreamChannelsQuery(search, false), page, AppConsts.StreamChannelsPageSize, cancellationToken);

        return View(new StreamChannelsAdminModel
        {
            Requests = new PagedListModel<StreamChannelRow>(requests),
            Channels = new PagedListModel<StreamChannelRow>(channels),
            Waiting = await streamChannelService.WaitingAsync(cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken),
            Search = q?.Trim(),
            ReturnUrl = Request.Path + Request.QueryString
        });
    }

    [HttpPost("{channelId:int}/approve")]
    public Task<IActionResult> Approve(int channelId, string? returnUrl, CancellationToken cancellationToken)
    {
        return Run(() => streamChannelService.ApproveAsync(channelId, currentUser.CommunityId, cancellationToken), returnUrl);
    }

    [HttpPost("{channelId:int}/refuse")]
    public Task<IActionResult> Refuse(int channelId, string? reason, string? returnUrl, CancellationToken cancellationToken)
    {
        return Run(() => streamChannelService.RefuseAsync(channelId, reason, currentUser.CommunityId, cancellationToken), returnUrl);
    }

    [HttpPost("{channelId:int}/revoke")]
    public Task<IActionResult> Revoke(int channelId, string? reason, string? returnUrl, CancellationToken cancellationToken)
    {
        return Run(() => streamChannelService.RevokeAsync(channelId, reason, cancellationToken), returnUrl);
    }

    private Task<IActionResult> Run(Func<Task> action, string? returnUrl)
    {
        return RunAsync<StreamChannelException>(action, () => Back(returnUrl, AppConsts.StreamChannelsAdminUrl));
    }
}
