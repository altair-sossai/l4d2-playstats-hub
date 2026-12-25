using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Support;

public static class BroadcastSamples
{
    public static Task<GameServer?> SetBroadcastAsync(this IServiceProvider services, int serverId, long? communityId = null, bool enabled = false, string? title = null, BroadcastPrivacy privacy = BroadcastPrivacy.Public, int? minimumPlayers = null, int? startAfterSeconds = null, int? stopAfterSeconds = null, int? delayInSeconds = null, BroadcastVideoQuality? videoQuality = null, BroadcastFramesPerSecond? framesPerSecond = null, int? videoBitrateInKbps = null)
    {
        var options = new ServerBroadcastOptions
        {
            Enabled = enabled,
            CommunityId = communityId,
            Title = title,
            Privacy = privacy,
            MinimumPlayers = minimumPlayers,
            StartAfterSeconds = startAfterSeconds,
            StopAfterSeconds = stopAfterSeconds,
            DelayInSeconds = delayInSeconds,
            VideoQuality = videoQuality,
            FramesPerSecond = framesPerSecond,
            VideoBitrateInKbps = videoBitrateInKbps
        };

        return services.GetRequiredService<IGameServerService>().SetBroadcastOptionsAsync(serverId, options);
    }
}
