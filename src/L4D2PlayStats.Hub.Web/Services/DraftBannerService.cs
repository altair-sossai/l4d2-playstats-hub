using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.Extensions.Caching.Memory;

namespace L4D2PlayStats.Hub.Web.Services;

public class DraftBannerService(IMemoryCache memoryCache, IChampionshipDraftService draftService, IChampionshipQueryService queryService, IClock clock) : IDraftBannerService
{
    public async Task<List<ChampionshipLiveDraft>> LiveAsync(CancellationToken cancellationToken = default)
    {
        if (memoryCache.TryGetValue(AppConsts.DraftBannerCacheKey, out List<ChampionshipLiveDraft>? cached) && cached != null)
            return cached;

        var drafts = await draftService.LiveAsync(cancellationToken);

        memoryCache.Set(AppConsts.DraftBannerCacheKey, drafts, TimeSpan.FromSeconds(AppConsts.DraftBannerCacheInSeconds));

        return drafts;
    }

    public async Task<ChampionshipNextGame?> NextGameAsync(CancellationToken cancellationToken = default)
    {
        if (memoryCache.TryGetValue(AppConsts.NextGameBannerCacheKey, out ChampionshipNextGame? cached))
            return cached;

        var game = await queryService.NextGameAsync(clock.UtcNow, cancellationToken);

        memoryCache.Set(AppConsts.NextGameBannerCacheKey, game, TimeSpan.FromSeconds(AppConsts.NextGameBannerCacheInSeconds));

        return game;
    }
}
