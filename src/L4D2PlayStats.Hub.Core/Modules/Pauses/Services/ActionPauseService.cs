using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Enums;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Models;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Pauses.Settings;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Pauses.Services;

public class ActionPauseService(ISettingsService settingsService, IClock clock) : IActionPauseService
{
    public async Task<ActionPause?> OwnAsync(SiteAction action, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<PauseSettings>(cancellationToken);
        var pause = settings.Actions.GetValueOrDefault(action);

        return pause?.IsActive(clock.UtcNow) == true ? pause : null;
    }

    public async Task<ActionPause?> ActiveAsync(SiteAction action, CancellationToken cancellationToken = default)
    {
        var own = await OwnAsync(action, cancellationToken);

        if (own != null || action is SiteAction.Everything or SiteAction.RemoteCommands)
            return own;

        return await OwnAsync(SiteAction.Everything, cancellationToken);
    }

    public async Task<bool> IsPausedAsync(SiteAction action, CancellationToken cancellationToken = default)
    {
        return await ActiveAsync(action, cancellationToken) != null;
    }

    public async Task SaveAsync(IReadOnlyDictionary<SiteAction, ActionPause> pauses, CancellationToken cancellationToken = default)
    {
        var settings = await settingsService.GetAsync<PauseSettings>(cancellationToken);

        foreach (var (action, pause) in pauses)
            settings.Actions[action] = pause;

        await settingsService.SaveAsync(settings, cancellationToken);
    }
}
