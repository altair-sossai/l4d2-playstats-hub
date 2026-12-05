using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Services.Contracts;

public interface IStreamChannelService
{
    Task<List<StreamChannel>> MineAsync(long communityId, CancellationToken cancellationToken = default);
    Task<Page<StreamChannelRow>> PageAsync(StreamChannelsQuery query, int page, int size, CancellationToken cancellationToken = default);
    Task<int> WaitingAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<long, List<StreamChannelLink>>> VisibleAsync(IReadOnlyCollection<long> communityIds, CancellationToken cancellationToken = default);
    Task AskAsync(long communityId, StreamPlatform platform, string? link, CancellationToken cancellationToken = default);
    Task HideAsync(long communityId, StreamPlatform platform, CancellationToken cancellationToken = default);
    Task ShowAsync(long communityId, StreamPlatform platform, CancellationToken cancellationToken = default);
    Task RemoveAsync(long communityId, StreamPlatform platform, CancellationToken cancellationToken = default);
    Task ApproveAsync(int channelId, long? answeredBy, CancellationToken cancellationToken = default);
    Task RefuseAsync(int channelId, string? reason, long? answeredBy, CancellationToken cancellationToken = default);
    Task RevokeAsync(int channelId, string? reason, CancellationToken cancellationToken = default);
}
