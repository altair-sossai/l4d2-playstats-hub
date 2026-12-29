using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class RecordingLinkDisplay
{
    public static IReadOnlyList<RecordingLinkType> Types { get; } = Enum.GetValues<RecordingLinkType>();

    public static string? Icon(RecordingLinkType type)
    {
        return type switch
        {
            RecordingLinkType.YouTube => StreamDisplay.Icon(StreamPlatform.YouTube),
            RecordingLinkType.Twitch => StreamDisplay.Icon(StreamPlatform.Twitch),
            RecordingLinkType.Kick => StreamDisplay.Icon(StreamPlatform.Kick),
            _ => null
        };
    }

    public static string Hint(RecordingLinkType type)
    {
        return type switch
        {
            RecordingLinkType.YouTube => "Watch on YouTube",
            RecordingLinkType.Twitch => "Watch on Twitch",
            RecordingLinkType.Kick => "Watch on Kick",
            _ => "Download the demo"
        };
    }

    public static string Pattern(RecordingLinkType type)
    {
        var hosts = RecordingLinks.Hosts(type);

        return hosts.Count == 0 ? "https?://.+" : $"https?://({string.Join("|", hosts.Select(host => host.Replace(".", "\\.")))})(/.*)?";
    }

    public static string Example(RecordingLinkType type)
    {
        return type switch
        {
            RecordingLinkType.YouTube => "https://www.youtube.com/watch?v=...",
            RecordingLinkType.Twitch => "https://www.twitch.tv/videos/...",
            RecordingLinkType.Kick => "https://kick.com/channel/videos/...",
            _ => "https://..."
        };
    }
}
