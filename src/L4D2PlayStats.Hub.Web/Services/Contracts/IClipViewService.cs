using L4D2PlayStats.Hub.Web.Models.Clips;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface IClipViewService
{
    Task<PlayerClipsModel?> PlayerAsync(long communityId, CancellationToken cancellationToken = default);
    Task<ClipPlayerModel?> VideoAsync(int clipId, CancellationToken cancellationToken = default);
}
