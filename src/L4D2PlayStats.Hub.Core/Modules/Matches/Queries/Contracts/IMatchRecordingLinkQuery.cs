using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;

public interface IMatchRecordingLinkQuery
{
    Task<IReadOnlyDictionary<int, List<RecordingLink>>> FindAsync(IReadOnlyCollection<int> matchIds, CancellationToken cancellationToken = default);
}
