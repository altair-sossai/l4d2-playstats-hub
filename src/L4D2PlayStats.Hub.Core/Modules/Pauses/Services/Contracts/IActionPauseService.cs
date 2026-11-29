using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;

public interface IActionPauseService
{
    Task<ActionPause?> OwnAsync(SiteAction action, CancellationToken cancellationToken = default);
    Task<ActionPause?> ActiveAsync(SiteAction action, CancellationToken cancellationToken = default);
    Task<bool> IsPausedAsync(SiteAction action, CancellationToken cancellationToken = default);
    Task SaveAsync(IReadOnlyDictionary<SiteAction, ActionPause> pauses, CancellationToken cancellationToken = default);
}
