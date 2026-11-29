using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Helpers;
using L4D2PlayStats.Hub.Web.Infrastructure.Filters;
using L4D2PlayStats.Hub.Web.Models.Live;
using Microsoft.AspNetCore.Mvc;

namespace L4D2PlayStats.Hub.Web.Controllers.Admin;

[RequireModule(HubModule.SiteChat)]
public class SiteChatAdminController(ISiteChatService siteChatService, IBanService banService, ISiteClock siteClock, ISettingsService settingsService) : AdminControllerBase
{
    [HttpGet(AppConsts.SiteChatAdminUrl)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var senders = await siteChatService.RecentSendersAsync(cancellationToken);

        return View(new SiteChatAdminModel
        {
            Senders = [.. senders.Select(sender => new RecentChatSenderResult(sender))],
            Banned = await banService.CountAsync(new BanListQuery(PlayerSearch.Of(null), BanListFilter.Active, BanScopes.SiteChat), cancellationToken),
            Limits = await settingsService.GetAsync<SiteChatSettings>(cancellationToken),
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        });
    }

    [HttpPost(AppConsts.SiteChatAdminUrl + "/limits")]
    public async Task<IActionResult> Limits(SiteChatSettings limits, CancellationToken cancellationToken)
    {
        await settingsService.SaveAsync(limits, cancellationToken);
        Saved();

        return Redirect(AdminTabs.Url(AppConsts.SiteChatAdminUrl, AppConsts.SiteChatLimitsTab));
    }

    [HttpGet(AppConsts.ChatBansUrl)]
    [HttpGet("/chat-bans")]
    public IActionResult ChatBans(string? q)
    {
        return RedirectPermanent(BanUrls.Admin(q, AppConsts.BansActiveTab, 1, BanScopes.SiteChat));
    }
}
