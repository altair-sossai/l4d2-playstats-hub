using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Extensions;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Live;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Api;

[Route("api/chat-bans")]
[Authorize(Policy = AppConsts.AdministratorPolicy)]
[AutoValidateAntiforgeryToken]
[RequireModule(HubModule.SiteChat)]
public class ChatBansApiController(IBanService banService, ISiteChatService siteChatService, ICurrentUser currentUser) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
    {
        var query = new BanListQuery(PlayerSearch.Of(null), BanListFilter.Active, BanScopes.SiteChat);
        var bans = await banService.PageAsync(query, 1, int.MaxValue, cancellationToken);

        return Ok(bans.Items.Select(ban => new ChatBanResult(ban)));
    }

    [HttpGet("recent-senders")]
    public async Task<IActionResult> GetRecentSendersAsync(CancellationToken cancellationToken)
    {
        var senders = await siteChatService.RecentSendersAsync(cancellationToken);

        return Ok(senders.Select(sender => new RecentChatSenderResult(sender)));
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] ChatBanCommand command, CancellationToken cancellationToken)
    {
        if (await InvalidAsync(command, cancellationToken) is { } invalid)
            return invalid;

        var communityId = SteamIdParser.Parse(command.CommunityId)!.Value;
        var ban = await banService.ActiveAsync(communityId, BanScopes.SiteChat, cancellationToken);

        if (ban == null)
            await banService.AddAsync(new BanRequest(communityId, command.Name, null, command.Reason) { Scopes = BanScopes.SiteChat }, currentUser.BanActor(), cancellationToken);
        else
            await banService.EditAsync(ban.Id, ban.Scopes, ban.EndsAtUtc, command.Reason, currentUser.BanActor(), cancellationToken);

        ban = await banService.ActiveAsync(communityId, BanScopes.SiteChat, cancellationToken);

        return ban == null ? Invalid(AppConsts.SteamIdInvalidMessage) : Ok(new ChatBanResult(ban));
    }

    [HttpDelete("{communityId:long}")]
    public async Task<IActionResult> DeleteAsync(long communityId, CancellationToken cancellationToken)
    {
        await banService.LiftScopeAsync(communityId, BanScopes.SiteChat, null, currentUser.BanActor(), cancellationToken);

        return NoContent();
    }
}
