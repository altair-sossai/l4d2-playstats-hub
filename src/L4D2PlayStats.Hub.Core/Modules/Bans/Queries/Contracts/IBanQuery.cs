using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Queries.Contracts;

/// <summary>
/// Reads the public list of bans. Shared by the bans page and the public API.
/// </summary>
public interface IBanQuery
{
    /// <summary>A page of the active bans that keep players out of the game servers, the newest first, filtered by a name, a Steam ID or a part of the reason.</summary>
    Task<Page<BanResult>> ActiveAsync(string? search, int page, int size, CancellationToken cancellationToken = default);
}
