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
        return RunAsync((me, token) => streamChannelService.AskAsync(me, platform, link, token), cancellationToken);
    }

    [HttpPost("{platform}/hide")]
    public Task<IActionResult> Hide(StreamPlatform platform, CancellationToken cancellationToken)
    {
        return RunAsync((me, token) => streamChannelService.HideAsync(me, platform, token), cancellationToken);
    }

    [HttpPost("{platform}/show")]
    public Task<IActionResult> Show(StreamPlatform platform, CancellationToken cancellationToken)
    {
        return RunAsync((me, token) => streamChannelService.ShowAsync(me, platform, token), cancellationToken);
    }

    [HttpPost("{platform}/remove")]
    public Task<IActionResult> Remove(StreamPlatform platform, CancellationToken cancellationToken)
    {
        return RunAsync((me, token) => streamChannelService.RemoveAsync(me, platform, token), cancellationToken);
    }

    private async Task<IActionResult> RunAsync(Func<long, CancellationToken, Task> action, CancellationToken cancellationToken)
    {
        if (currentUser.CommunityId is not { } me)
            return Challenge();

        return await RunAsync<StreamChannelException>(() => action(me, cancellationToken), () => Redirect(AppConsts.StreamChannelsUrl));
    }
}
