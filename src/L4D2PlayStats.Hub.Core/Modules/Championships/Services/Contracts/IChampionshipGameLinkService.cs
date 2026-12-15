using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

public interface IChampionshipGameLinkService
{
    Task SaveAsync(int seriesId, IReadOnlyList<ChampionshipGameLinkForm> links, long? savedBy, CancellationToken cancellationToken = default);
}
