using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Web.Models.Bans;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface IBanViewService
{
    Task<Ban?> OwnAsync(BanScopes scope, CancellationToken cancellationToken = default);
    Task<PlayerBanModel?> PlayerAsync(long communityId, CancellationToken cancellationToken = default);
    Task<Page<BanStoryModel>> PageAsync(string? search, int page, CancellationToken cancellationToken = default);
    Task<List<BanStoryModel>> MineAsync(CancellationToken cancellationToken = default);

    /// <summary>The page of a ban. Null when whoever is looking may not see it.</summary>
    Task<BanStoryModel?> StoryAsync(int banId, CancellationToken cancellationToken = default);
}
