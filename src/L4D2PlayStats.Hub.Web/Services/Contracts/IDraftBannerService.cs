using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface IDraftBannerService
{
    Task<List<ChampionshipLiveDraft>> LiveAsync(CancellationToken cancellationToken = default);
    Task<ChampionshipNextGame?> NextGameAsync(CancellationToken cancellationToken = default);
}
