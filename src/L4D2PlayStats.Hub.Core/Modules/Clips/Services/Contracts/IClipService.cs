using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;

public interface IClipService
{
    Task<ClipRequestResult> RequestAsync(GameServer server, ClipCommand command, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Keeps a moment for the administration, without the limits of the players and without telling them. Null when the server has no broadcast.
    /// </summary>
    Task<Clip?> RecordAsync(GameServer server, ClipCommand command, DateTime moment, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Cuts each moment out of the broadcast that showed it, without keeping a clip. The moments nobody broadcast are left out.
    /// </summary>
    Task<IReadOnlyDictionary<GameMoment, Clip>> CutsAsync(IReadOnlyCollection<GameMoment> moments, CancellationToken cancellationToken = default);

    Task<bool> SetCameraAsync(GameServer server, int clipId, IReadOnlyCollection<CameraStretch> stretches, CancellationToken cancellationToken = default);
    Task<int> PrepareAsync(CancellationToken cancellationToken = default);
    Task<Clip?> FindAsync(int clipId, CancellationToken cancellationToken = default);
    Task<Page<Clip>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<Clip>> PublishedPageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<Clip>> OfPlayerAsync(long communityId, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<Clip>> PublishedOfPlayerAsync(long communityId, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<Clip>> OfAccusedAsync(long requesterId, long accusedId, int page, int size, CancellationToken cancellationToken = default);
    Task<Clip?> FindOfAccusedAsync(int clipId, long requesterId, long accusedId, CancellationToken cancellationToken = default);
    Task UpdateAsync(int clipId, long communityId, ClipEdit edit, CancellationToken cancellationToken = default);
    Task DeleteAsync(int clipId, long communityId, CancellationToken cancellationToken = default);
    Task RemoveAsync(int clipId, string? reason, CancellationToken cancellationToken = default);
}
