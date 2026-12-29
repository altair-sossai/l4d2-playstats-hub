using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Models;

/// <summary>
/// A recording of a game: a video on YouTube, Twitch or Kick, or a demo to download.
/// </summary>
public class ChampionshipGameLinkResult
{
    /// <summary>Kind of the link.</summary>
    /// <example>YouTube</example>
    public required RecordingLinkType Type { get; init; }

    /// <summary>Address of the video or of the demo.</summary>
    /// <example>https://www.youtube.com/watch?v=dQw4w9WgXcQ</example>
    public required string Url { get; init; }
}
