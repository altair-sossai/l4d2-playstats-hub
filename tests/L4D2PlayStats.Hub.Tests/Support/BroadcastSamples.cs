using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Models;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;
using L4D2PlayStats.Hub.Core.Modules.Servers.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Support;

public static class BroadcastSamples
{
    public const string Video = "dQw4w9WgXcQ";
    public const string Map = "c8m3_sewers";
    public const string Campaign = "No Mercy";

    public static Task<GameServer?> SetBroadcastAsync(this IServiceProvider services, int serverId, long? communityId = null, bool enabled = false, string? title = null, BroadcastPrivacy privacy = BroadcastPrivacy.Public, int? minimumPlayers = null, int? startAfterSeconds = null, int? stopAfterSeconds = null, int? maximumPerMatch = null, int? delayInSeconds = null, BroadcastVideoQuality? videoQuality = null, BroadcastFramesPerSecond? framesPerSecond = null, int? videoBitrateInKbps = null)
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
            MaximumPerMatch = maximumPerMatch,
            DelayInSeconds = delayInSeconds,
            VideoQuality = videoQuality,
            FramesPerSecond = framesPerSecond,
            VideoBitrateInKbps = videoBitrateInKbps
        };

        return services.GetRequiredService<IGameServerService>().SetBroadcastOptionsAsync(serverId, options);
    }

    public static async Task OnAirAsync(this IServiceProvider services, GameServer server, DateTime capturedAt, double position, string video = Video, string map = Map)
    {
        var presence = services.GetRequiredService<IGameServerPresence>();
        var broadcasts = services.GetRequiredService<IBroadcastService>();

        presence.Signal(server.Id, new GameServerSignal { Map = map, Configuration = "Zonemod" });
        presence.BroadcastOnAir(server.Id, video);

        await broadcasts.RecordAsync(server, video, new BroadcastPosition(capturedAt, position));
    }

    public static void Play(this IServiceProvider services, GameServer server, params (long CommunityId, string Name, LiveTeam Team)[] players)
    {
        var store = services.GetRequiredService<ILiveServerStore>();
        var state = store.For(server.Id);

        state.Update(new LiveScoreboard { SurvivorScore = 1234, InfectedScore = 987 });
        state.Update(new LiveRound { InSecondHalfOfRound = true });
        state.Update(new PlayersCommand
        {
            Survivors = [.. players.Where(player => player.Team == LiveTeam.Survivor).Select(player => new LiveSurvivor { CommunityId = player.CommunityId.ToString(), Name = player.Name })],
            Infecteds = [.. players.Where(player => player.Team == LiveTeam.Infected).Select(player => new LiveInfected { CommunityId = player.CommunityId.ToString(), Name = player.Name })],
            Spectators = [.. players.Where(player => player.Team == LiveTeam.Spectator).Select(player => new LivePlayer { CommunityId = player.CommunityId.ToString(), Name = player.Name })]
        });
    }
}
