using L4D2PlayStats.Hub.Core.Infrastructure.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Recordings.Helpers;

public static class RecordingLinks
{
    public const string NotAWebAddressMessage = "Links must start with http:// or https://.";

    public static List<RecordingLink> Filled(IEnumerable<RecordingLink> links)
    {
        return links
            .Select(link => link with { Url = Text.Clip(link.Url, AppConsts.RecordingLinkUrlMaxLength) ?? string.Empty, Channel = Text.Clip(link.Channel, AppConsts.RecordingLinkChannelMaxLength) })
            .Where(link => link.Url.Length > 0)
            .DistinctBy(link => link.Url, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string? Error(IReadOnlyCollection<RecordingLink> links)
    {
        if (links.Count > AppConsts.RecordingLinksMaximum)
            return "A game has at most five links. Remove one before adding another.";

        return links.Select(Error).FirstOrDefault(error => error != null);
    }

    public static IReadOnlyList<string> Hosts(RecordingLinkType type)
    {
        return type switch
        {
            RecordingLinkType.YouTube => [.. AppConsts.YouTubeHosts, AppConsts.YouTubeShortHost],
            RecordingLinkType.Twitch => [.. AppConsts.TwitchHosts, AppConsts.TwitchClipsHost],
            RecordingLinkType.Kick => AppConsts.KickHosts,
            _ => []
        };
    }

    public static string WrongAddressMessage(RecordingLinkType type)
    {
        return type switch
        {
            RecordingLinkType.YouTube => "This is not a link to YouTube.",
            RecordingLinkType.Twitch => "This is not a link to Twitch.",
            RecordingLinkType.Kick => "This is not a link to Kick.",
            _ => NotAWebAddressMessage
        };
    }

    private static string? Error(RecordingLink link)
    {
        if (!Enum.IsDefined(link.Type))
            return "Choose the type of the link.";

        if (!SafeUrl.IsHttp(link.Url))
            return NotAWebAddressMessage;

        var hosts = Hosts(link.Type);
        var address = new Uri(link.Url);

        return hosts.Count == 0 || hosts.Contains(address.Host, StringComparer.OrdinalIgnoreCase) ? null : WrongAddressMessage(link.Type);
    }
}
