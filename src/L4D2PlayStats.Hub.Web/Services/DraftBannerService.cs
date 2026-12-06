using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Web.Services.Contracts;
using Microsoft.Extensions.Caching.Memory;

namespace L4D2PlayStats.Hub.Web.Services;

public class DraftBannerService(IMemoryCache memoryCache, IChampionshipDraftService draftService) : IDraftBannerService
{
    public async Task<List<ChampionshipLiveDraft>> LiveAsync(CancellationToken cancellationToken = default)
    {
        if (memoryCache.TryGetValue(AppConsts.DraftBannerCacheKey, out List<ChampionshipLiveDraft>? cached) && cached != null)
            return cached;

        var drafts = await draftService.LiveAsync(cancellationToken);

        memoryCache.Set(AppConsts.DraftBannerCacheKey, drafts, TimeSpan.FromSeconds(AppConsts.DraftBannerCacheInSeconds));

        return drafts;
    }
}
