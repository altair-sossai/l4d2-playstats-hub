using L4D2PlayStats.Hub.Core.Modules.Bans.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Queries.Contracts;

public interface IBanStoryQuery
{
    /// <summary>The stories of the bans, in the same order.</summary>
    Task<List<BanStory>> FindAsync(IReadOnlyCollection<Ban> bans, CancellationToken cancellationToken = default);
}
