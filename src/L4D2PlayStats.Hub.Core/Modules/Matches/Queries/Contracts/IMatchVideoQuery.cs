using L4D2PlayStats.Hub.Core.Modules.Matches.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Queries.Contracts;

public interface IMatchVideoQuery
{
    Task<IReadOnlyDictionary<int, MatchVideo>> FindAsync(IReadOnlyCollection<MatchResult> matches, CancellationToken cancellationToken = default);
}
