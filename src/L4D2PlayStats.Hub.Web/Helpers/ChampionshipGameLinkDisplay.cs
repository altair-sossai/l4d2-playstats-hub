using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class ChampionshipGameLinkDisplay
{
    public static IReadOnlyList<ChampionshipGameLinkType> Types { get; } = Enum.GetValues<ChampionshipGameLinkType>();

    public static string? Icon(ChampionshipGameLinkType type)
    {
        return type switch
        {
            ChampionshipGameLinkType.YouTube => StreamDisplay.Icon(StreamPlatform.YouTube),
            ChampionshipGameLinkType.Twitch => StreamDisplay.Icon(StreamPlatform.Twitch),
            ChampionshipGameLinkType.Kick => StreamDisplay.Icon(StreamPlatform.Kick),
            _ => null
        };
    }

    public static string Name(ChampionshipGameLinkType type)
    {
        return type == ChampionshipGameLinkType.Demo ? "Demo" : type.ToString();
    }

    public static string Hint(ChampionshipGameLinkType type)
    {
        return type switch
        {
            ChampionshipGameLinkType.YouTube => "Watch on YouTube",
            ChampionshipGameLinkType.Twitch => "Watch on Twitch",
            ChampionshipGameLinkType.Kick => "Watch on Kick",
            _ => "Download the demo"
        };
    }

    public static string Pattern(ChampionshipGameLinkType type)
    {
        var hosts = ChampionshipGameLinks.Hosts(type);

        return hosts.Count == 0 ? "https?://.+" : $"https?://({string.Join("|", hosts.Select(host => host.Replace(".", "\\.")))})(/.*)?";
    }

    public static string Invalid(ChampionshipGameLinkType type)
    {
        return type switch
        {
            ChampionshipGameLinkType.YouTube => "This is not a link to YouTube.",
            ChampionshipGameLinkType.Twitch => "This is not a link to Twitch.",
            ChampionshipGameLinkType.Kick => "This is not a link to Kick.",
            _ => "Links must start with http:// or https://."
        };
    }

    public static string Example(ChampionshipGameLinkType type)
    {
        return type switch
        {
            ChampionshipGameLinkType.YouTube => "https://www.youtube.com/watch?v=...",
            ChampionshipGameLinkType.Twitch => "https://www.twitch.tv/videos/...",
            ChampionshipGameLinkType.Kick => "https://kick.com/channel/videos/...",
            _ => "https://..."
        };
    }
}
