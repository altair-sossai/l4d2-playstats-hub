using L4D2PlayStats.Hub.Core.Modules.Championships.Models;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

/// <summary>
/// What the banners of the championships at the top of the site show: the drafts happening now and the nearest scheduled game.
/// </summary>
public interface IDraftBannerService
{
    Task<List<ChampionshipLiveDraft>> LiveAsync(CancellationToken cancellationToken = default);
    Task<ChampionshipNextGame?> NextGameAsync(CancellationToken cancellationToken = default);
}
