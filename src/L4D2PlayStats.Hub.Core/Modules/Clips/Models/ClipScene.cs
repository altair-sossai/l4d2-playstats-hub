using L4D2PlayStats.Hub.Core.Modules.Live.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Models;

/// <summary>What a game server is playing when a clip is made.</summary>
public class ClipScene
{
    public required LiveSnapshot Snapshot { get; init; }
    public string? VideoId { get; init; }
    public string? Map { get; init; }
    public string? Campaign { get; init; }
    public string? ConfigurationName { get; init; }
}
