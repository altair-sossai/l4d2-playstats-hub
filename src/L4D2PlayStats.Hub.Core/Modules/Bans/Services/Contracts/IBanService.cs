using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Services.Contracts;

public interface IBanService
{
    Task<Ban?> FindAsync(int banId, CancellationToken cancellationToken = default);
    Task<Ban?> ActiveAsync(long communityId, BanScopes scopes, CancellationToken cancellationToken = default);
    Task<List<Ban>> ActiveListAsync(long communityId, CancellationToken cancellationToken = default);
    Task<bool> IsBannedAsync(long communityId, BanScopes scope, CancellationToken cancellationToken = default);
    Task<HashSet<long>> BannedAsync(IReadOnlyCollection<long> communityIds, BanScopes scopes, CancellationToken cancellationToken = default);
    Task<Page<Ban>> PageAsync(BanListQuery query, int page, int size, CancellationToken cancellationToken = default);
    Task<int> CountAsync(BanListQuery query, CancellationToken cancellationToken = default);
    Task<List<Ban>> HistoryAsync(long communityId, CancellationToken cancellationToken = default);
    Task<BanSaveResult> AddAsync(BanRequest request, BanActor actor, CancellationToken cancellationToken = default);
    Task<BanSaveResult> EditAsync(int banId, BanScopes scopes, DateTime? endsAtUtc, string? reason, BanActor actor, CancellationToken cancellationToken = default);
    Task<bool> LiftAsync(int banId, string? reason, BanActor actor, CancellationToken cancellationToken = default);
    Task<bool> LiftScopeAsync(long communityId, BanScopes scope, string? reason, BanActor actor, CancellationToken cancellationToken = default);
    Task<Ban?> CaptureAsync(GameBanCommand? command, string? serverName, CancellationToken cancellationToken = default);
    Task<bool> CaptureLiftAsync(GameUnbanCommand? command, CancellationToken cancellationToken = default);
    Task<Ban?> AttemptAsync(long communityId, CancellationToken cancellationToken = default);
    Task<BanImport> ImportAsync(string? text, BanActor actor, CancellationToken cancellationToken = default);
}
