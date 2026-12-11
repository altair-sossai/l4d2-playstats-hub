using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;

public interface IChampionshipServerService
{
    Task<ChampionshipServerSession?> ActiveAsync(int serverId, CancellationToken cancellationToken = default);
}
