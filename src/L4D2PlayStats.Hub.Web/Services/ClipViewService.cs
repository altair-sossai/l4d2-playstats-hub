using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Web.Infrastructure.Authentication.Contracts;
using L4D2PlayStats.Hub.Web.Models.Clips;
using L4D2PlayStats.Hub.Web.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Services;

public class ClipViewService(IClipService clipService, ISettingsService settingsService, ISiteClock siteClock, ICurrentUser currentUser) : IClipViewService
{
    public async Task<PlayerClipsModel?> PlayerAsync(long communityId, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);

        if (!modules.IsEnabled(HubModule.Clips))
            return null;

        var mine = currentUser.ItIsMe(communityId);

        var clips = mine
            ? await clipService.OfPlayerAsync(communityId, 1, AppConsts.PlayerClipsCount, cancellationToken)
            : await clipService.PublishedOfPlayerAsync(communityId, 1, AppConsts.PlayerClipsCount, cancellationToken);

        return new PlayerClipsModel(communityId, clips, mine, await siteClock.ZoneAsync(cancellationToken));
    }
}
