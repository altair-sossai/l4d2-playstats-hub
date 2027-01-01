using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Models;

public class ServerBroadcastOptions
{
    public required bool Enabled { get; init; }
    public required long? CommunityId { get; init; }
    public required string? Title { get; init; }
    public required BroadcastPrivacy Privacy { get; init; }
    public required int? MinimumPlayers { get; init; }
    public required int? StartAfterSeconds { get; init; }
    public required int? StopAfterSeconds { get; init; }
    public required int? MaximumPerMatch { get; init; }
    public required int? DelayInSeconds { get; init; }
    public required BroadcastVideoQuality? VideoQuality { get; init; }
    public required BroadcastFramesPerSecond? FramesPerSecond { get; init; }
    public required int? VideoBitrateInKbps { get; init; }
}
