using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.Streams.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Streams;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
[RequireModule(HubModule.StreamChannels)]
[Route(AppConsts.StreamChannelsUrl)]
public class StreamChannelsController(IStreamChannelService streamChannelService, ISiteClock siteClock, ICurrentUser currentUser) : HubControllerBase
{
    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken = default)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        return View(new StreamChannelsModel(me, await streamChannelService.MineAsync(me, cancellationToken), await siteClock.ZoneAsync(cancellationToken)));
    }

    [HttpPost("{platform}")]
    public Task<IActionResult> Ask(StreamPlatform platform, string? link, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<StreamChannelException>(currentUser, me => streamChannelService.AskAsync(me, platform, link, cancellationToken), () => Redirect(AppConsts.StreamChannelsUrl));
    }

    [HttpPost("{platform}/hide")]
    public Task<IActionResult> Hide(StreamPlatform platform, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<StreamChannelException>(currentUser, me => streamChannelService.HideAsync(me, platform, cancellationToken), () => Redirect(AppConsts.StreamChannelsUrl));
    }

    [HttpPost("{platform}/show")]
    public Task<IActionResult> Show(StreamPlatform platform, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<StreamChannelException>(currentUser, me => streamChannelService.ShowAsync(me, platform, cancellationToken), () => Redirect(AppConsts.StreamChannelsUrl));
    }

    [HttpPost("{platform}/remove")]
    public Task<IActionResult> Remove(StreamPlatform platform, CancellationToken cancellationToken)
    {
        return RunSignedInAsync<StreamChannelException>(currentUser, me => streamChannelService.RemoveAsync(me, platform, cancellationToken), () => Redirect(AppConsts.StreamChannelsUrl));
    }
}
