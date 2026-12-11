using L4D2PlayStats.Hub.Core.Modules.Administrators.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Settings;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Live.Services;

public class SiteChatService(
    ILiveServerStore store,
    IBanService banService,
    IAdministratorService administratorService,
    ISettingsService settingsService,
    IActionPauseService pauseService,
    IRemoteCommandService remoteCommandService,
    IChampionshipServerService championshipServers) : ISiteChatService
{
    public async Task<SiteChatResult> SendAsync(GameServer server, SiteChatUser user, string? message, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        if (!modules.IsEnabled(HubModule.SiteChat))
            return SiteChatResult.Failed(SiteChatError.Disabled);

        var ban = await banService.ActiveAsync(user.CommunityId, BanScopes.SiteChat, cancellationToken);
        if (ban != null)
            return SiteChatResult.Failed(SiteChatError.Banned, ban.Reason);

        var administrator = await administratorService.IsAdministratorAsync(user.CommunityId, cancellationToken);
        if (!administrator && await pauseService.IsPausedAsync(SiteAction.SiteChat, cancellationToken))
            return SiteChatResult.Failed(SiteChatError.Paused);

        if (!administrator && await championshipServers.ActiveAsync(server.Id, cancellationToken) is { CloseSiteChat: true })
            return SiteChatResult.Failed(SiteChatError.ChampionshipGame);

        var state = store.For(server.Id);
        var limits = await settingsService.GetAsync<SiteChatSettings>(cancellationToken);
        var result = state.AddSiteMessage(user, message, administrator, limits);

        if (result.Success && administrator)
            await remoteCommandService.QueueAsync(server, user.CommunityId, user.Name, message, cancellationToken);

        return result;
    }

    public async Task<List<RecentChatSender>> RecentSendersAsync(CancellationToken cancellationToken = default)
    {
        var latest = store.States
            .SelectMany(state => state.SiteMessages)
            .GroupBy(message => message.UserId)
            .Select(group => group.OrderByDescending(message => message.When).First())
            .OrderByDescending(message => message.When)
            .Take(AppConsts.SiteChatRecentSenders)
            .ToList();

        var banned = await banService.BannedAsync([.. latest.Select(message => message.UserId)], BanScopes.SiteChat, cancellationToken);

        return [.. latest.Select(message => new RecentChatSender(message.UserId, message.Name, message.Text, message.When, banned.Contains(message.UserId)))];
    }
}
