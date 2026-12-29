using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;

public interface IMatchRecordingLinkService
{
    Task SaveAsync(int matchId, IReadOnlyList<RecordingLink> links, CancellationToken cancellationToken = default);
}
