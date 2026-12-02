using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Queries.Contracts;

/// <summary>
/// Reads the game servers turned on by the administration and what is happening in them, with the delay of the live page. Shared by the servers pages and the public API.
/// </summary>
public interface IServerQuery
{
    /// <summary>Every server turned on, by name.</summary>
    Task<IReadOnlyList<ServerResult>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>What is happening now in a server, or null when it does not exist or is turned off.</summary>
    Task<ServerLiveResult?> LiveAsync(string publicId, CancellationToken cancellationToken = default);

    /// <summary>The chat messages and plays of a server after the item <paramref name="after"/>, oldest first, or null when the server does not exist or is turned off.</summary>
    Task<IReadOnlyList<LiveFeedItemResult>?> FeedAsync(string publicId, long after, CancellationToken cancellationToken = default);
}
