using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Models.Live;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.AspNetCore.WebUtilities;

namespace L4D2PlayStats.Hub.Web.Services;

public class LiveViewService(
    IGameServerService gameServerService,
    IGameServerPresence presence,
    ILiveDataService liveDataService,
    ICampaignService campaignService,
    ISettingsService settingsService,
    ISiteClock siteClock,
    IBanService banService,
    ICurrentUser currentUser,
    ICampaignImageService campaignImageService,
    IStreamChannelService streamChannelService,
    IChampionshipServerService championshipServers) : ILiveViewService
{
    public Task<GameServer?> FindServerAsync(string publicId, CancellationToken cancellationToken = default)
    {
        return gameServerService.FindEnabledAsync(publicId, cancellationToken);
    }

    public Task<List<GameServer>> EnabledServersAsync(CancellationToken cancellationToken = default)
    {
        return gameServerService.ListEnabledAsync(cancellationToken);
    }

    public async Task<ServerListViewModel> ListAsync(CancellationToken cancellationToken = default)
    {
        var cards = new List<ServerCardViewModel>();

        foreach (var server in await EnabledServersAsync(cancellationToken))
            cards.Add(await CardAsync(server, cancellationToken));

        return new ServerListViewModel { Servers = cards };
    }

    public async Task<ServerCardViewModel?> MainServerAsync(CancellationToken cancellationToken = default)
    {
        return (await ListAsync(cancellationToken)).Main;
    }

    public Task<ServerCardViewModel> CardAsync(GameServer server, CancellationToken cancellationToken = default)
    {
        return CardAsync(server, false, cancellationToken);
    }

    public Task<ServerCardViewModel> PlayersAsync(GameServer server, CancellationToken cancellationToken = default)
    {
        return CardAsync(server, true, cancellationToken);
    }

    private async Task<ServerCardViewModel> CardAsync(GameServer server, bool channels, CancellationToken cancellationToken)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var catalog = await campaignService.GetCatalogAsync(cancellationToken);
        var status = presence.GetStatus(server);
        var campaign = LiveServerFacts.Campaign(catalog, status.Signal?.Map);
        var snapshot = liveDataService.Snapshot(server);

        return new ServerCardViewModel
        {
            Server = server,
            Status = status,
            Snapshot = snapshot,
            Campaign = campaign,
            CampaignImage = campaignImageService.Url(campaign),
            AntiCheatPage = modules.IsEnabled(HubModule.AntiCheat),
            Channels = channels && modules.IsEnabled(HubModule.StreamChannels) ? await streamChannelService.VisibleAsync(PlayerIds(snapshot), cancellationToken) : new Dictionary<long, List<StreamChannelLink>>()
        };
    }

    public async Task<LiveServerViewModel> LiveAsync(GameServer server, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var site = await settingsService.GetAsync<SiteSettings>(cancellationToken);
        var broadcast = await settingsService.GetAsync<BroadcastSettings>(cancellationToken);
        var communityId = currentUser.CommunityId;
        var chatEnabled = modules.IsEnabled(HubModule.SiteChat);

        return new LiveServerViewModel
        {
            Card = await PlayersAsync(server, cancellationToken),
            Servers = (await ListAsync(cancellationToken)).Servers,
            Feed = await FeedAsync(server, 0, cancellationToken),
            ChatEnabled = chatEnabled,
            RemoteCommandsEnabled = modules.IsEnabled(HubModule.RemoteCommands),
            ChatBan = chatEnabled && communityId != null ? await banService.ActiveAsync(communityId.Value, BanScopes.SiteChat, cancellationToken) : null,
            ChampionshipChat = chatEnabled && await championshipServers.ActiveAsync(server.Id, cancellationToken) is { CloseSiteChat: true } session ? session : null,
            Administrator = await currentUser.IsAdministratorAsync(),
            SiteName = site.Name,
            BroadcastSubscribeUrl = broadcast.YouTubeChannelUrl == null ? null : QueryHelpers.AddQueryString(broadcast.YouTubeChannelUrl, AppConsts.YouTubeSubscribeParameter, AppConsts.YouTubeSubscribeValue)
        };
    }

    public async Task<LiveFeedViewModel> FeedAsync(GameServer server, long after, CancellationToken cancellationToken = default)
    {
        return new LiveFeedViewModel
        {
            PublicId = server.PublicId,
            Items = liveDataService.FeedAfter(server, after),
            TimeZone = await siteClock.ZoneAsync(cancellationToken)
        };
    }

    private static List<long> PlayerIds(LiveSnapshot snapshot)
    {
        return snapshot.Survivors.Cast<LivePlayer>().Concat(snapshot.Infecteds).Concat(snapshot.Spectators).Where(player => !player.IsBot && player.Id != null).Select(player => player.Id!.Value).ToList();
    }
}
