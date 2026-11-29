using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;

public interface INameRequestService
{
    Task<Page<NameRequest>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<NameRequest>> PageAsync(long communityId, int page, int size, CancellationToken cancellationToken = default);
    Task<int> PendingAsync(CancellationToken cancellationToken = default);
    Task<bool> IsPendingAsync(long communityId, CancellationToken cancellationToken = default);
    Task AskAsync(long communityId, string? name, CancellationToken cancellationToken = default);
    Task CancelAsync(int requestId, long communityId, CancellationToken cancellationToken = default);
    Task ApproveAsync(int requestId, long? answeredBy, CancellationToken cancellationToken = default);
    Task RefuseAsync(int requestId, long? answeredBy, CancellationToken cancellationToken = default);
}
