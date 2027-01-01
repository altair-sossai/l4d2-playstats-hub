using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Bans.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Models.Bans;
using L4D2PlayStats.Hub.Web.Models.Clips;
using L4D2PlayStats.Hub.Web.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Services;

public class BanViewService(
    ISettingsService settingsService,
    IBanService banService,
    IBanStoryQuery storyQuery,
    ICampaignService campaignService,
    IDisplayNameStore displayNames,
    ISiteClock siteClock,
    IClock clock,
    ICurrentUser currentUser) : IBanViewService
{
    public async Task<Ban?> OwnAsync(BanScopes scope, CancellationToken cancellationToken = default)
    {
        return currentUser.CommunityId is { } me ? await banService.ActiveAsync(me, scope, cancellationToken) : null;
    }

    public async Task<PlayerBanModel?> PlayerAsync(long communityId, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        if (!modules.IsEnabled(HubModule.Bans))
            return null;

        var ban = await banService.ActiveAsync(communityId, BanScopes.Servers, cancellationToken);

        if (ban == null)
            return null;

        var name = ban.ShownName(displayNames);

        return new PlayerBanModel(ban, name, await siteClock.ZoneAsync(cancellationToken));
    }

    public async Task<Page<BanStoryModel>> PageAsync(string? search, int page, CancellationToken cancellationToken = default)
    {
        var bans = await banService.PageAsync(BanLists.Public(search), page, AppConsts.BansPublicPageSize, cancellationToken);
        var stories = await StoriesAsync(bans.Items, cancellationToken);

        return new Page<BanStoryModel>(stories, bans.Number, bans.Size, bans.Total);
    }

    public async Task<List<BanStoryModel>> MineAsync(CancellationToken cancellationToken = default)
    {
        return currentUser.CommunityId is { } me ? await StoriesAsync(await banService.ActiveListAsync(me, cancellationToken), cancellationToken) : [];
    }

    public async Task<BanStoryModel?> StoryAsync(int banId, CancellationToken cancellationToken = default)
    {
        var ban = await banService.FindAsync(banId, cancellationToken);

        if (ban == null)
            return null;

        var open = ban.Scopes.HasFlag(BanScopes.Servers) && ban.Status(clock.UtcNow) == BanStatus.Active;

        if (!open && !currentUser.ItIsMe(ban.CommunityId) && !await currentUser.IsAdministratorAsync())
            return null;

        var stories = await StoriesAsync([ban], cancellationToken);

        return stories[0];
    }

    private async Task<List<BanStoryModel>> StoriesAsync(IReadOnlyCollection<Ban> bans, CancellationToken cancellationToken)
    {
        var stories = await storyQuery.FindAsync(bans, cancellationToken);
        var catalog = await campaignService.GetCatalogAsync(cancellationToken);
        var broadcast = await settingsService.GetAsync<BroadcastSettings>(cancellationToken);
        var timeZone = await siteClock.ZoneAsync(cancellationToken);
        var now = clock.UtcNow;

        return
        [
            .. stories.Select(story => new BanStoryModel(story, now)
            {
                Name = story.Ban.ShownName(displayNames),
                Campaign = LiveServerFacts.Campaign(catalog, story.Map),
                Video = story.Clip == null ? null : new ClipPlayerModel(story.Clip, broadcast.PositionAdjustmentInSeconds, now),
                Mine = currentUser.ItIsMe(story.Ban.CommunityId),
                TimeZone = timeZone
            })
        ];
    }
}
