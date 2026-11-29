using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Web.Models.Bans;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface IBanViewService
{
    Task<Ban?> OwnAsync(BanScopes scope, CancellationToken cancellationToken = default);
    Task<PlayerBanModel?> PlayerAsync(long communityId, CancellationToken cancellationToken = default);
}
