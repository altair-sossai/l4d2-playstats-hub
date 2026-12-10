using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Streams.Helpers;

public static class StreamLinks
{
    public static bool TryParse(StreamPlatform platform, string? input, out string channel)
    {
        channel = string.Empty;

        var text = input?.Trim();

        if (string.IsNullOrEmpty(text) || text.Length > AppConsts.StreamLinkInputMaxLength)
            return false;

        var segments = Segments(platform, text, out var address);

        if (segments == null || segments.Length == 0)
            return false;

        var parsed = platform switch
        {
            StreamPlatform.YouTube => YouTube(segments, address),
            StreamPlatform.Twitch => Name(WithoutHandle(segments[0]), AppConsts.TwitchNamePattern),
            StreamPlatform.Kick => Name(WithoutHandle(segments[0]), AppConsts.KickNamePattern),
            _ => address && !IsHandle(segments[0]) ? null : Name(WithoutHandle(segments[0]), AppConsts.TikTokNamePattern)
        };

        if (parsed == null || parsed.Length > AppConsts.StreamChannelMaxLength)
            return false;

        channel = parsed;

        return true;
    }

    public static string Url(StreamPlatform platform, string channel)
    {
        return platform switch
        {
            StreamPlatform.YouTube => AppConsts.YouTubeUrl + channel,
            StreamPlatform.Twitch => AppConsts.TwitchUrl + channel,
            StreamPlatform.Kick => AppConsts.KickUrl + channel,
            _ => AppConsts.TikTokUrl + channel
        };
    }

    public static string LiveUrl(StreamPlatform platform, string channel)
    {
        return platform is StreamPlatform.YouTube or StreamPlatform.TikTok ? Url(platform, channel) + AppConsts.StreamLivePath : Url(platform, channel);
    }

    public static string Text(StreamPlatform platform, string channel)
    {
        return platform == StreamPlatform.TikTok ? AppConsts.StreamHandlePrefix + channel : channel;
    }

    public static StreamPlatform? PlatformOf(string? url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return null;

        if (uri.Host.Equals(AppConsts.YouTubeShortHost, StringComparison.OrdinalIgnoreCase))
            return StreamPlatform.YouTube;

        return Enum.GetValues<StreamPlatform>().Cast<StreamPlatform?>().FirstOrDefault(platform => Hosts(platform!.Value).Contains(uri.Host, StringComparer.OrdinalIgnoreCase));
    }

    public static string Handle(string channel)
    {
        var name = channel[(channel.LastIndexOf('/') + 1)..];

        return name.StartsWith(AppConsts.StreamHandlePrefix, StringComparison.Ordinal) ? name : AppConsts.StreamHandlePrefix + name;
    }

    private static string[]? Segments(StreamPlatform platform, string text, out bool address)
    {
        var hosts = Hosts(platform);
        var url = text.Contains(Uri.SchemeDelimiter, StringComparison.Ordinal) ? text : Uri.UriSchemeHttps + Uri.SchemeDelimiter + text;

        address = Uri.TryCreate(url, UriKind.Absolute, out var uri) && hosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase);

        if (address)
        {
            if (uri!.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
                return null;

            return uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries).Select(Uri.UnescapeDataString).ToArray();
        }

        if (text.Contains('/') || text.Contains(':') || (text.Contains('.') && !IsHandle(text)))
            return null;

        return [text];
    }

    private static string[] Hosts(StreamPlatform platform)
    {
        return platform switch
        {
            StreamPlatform.YouTube => AppConsts.YouTubeHosts,
            StreamPlatform.Twitch => AppConsts.TwitchHosts,
            StreamPlatform.Kick => AppConsts.KickHosts,
            _ => AppConsts.TikTokHosts
        };
    }

    private static string? YouTube(string[] segments, bool address)
    {
        var first = segments[0];

        if (first.StartsWith(AppConsts.StreamHandlePrefix, StringComparison.Ordinal))
            return Name(first[1..], AppConsts.YouTubeHandlePattern) is { } handle ? AppConsts.StreamHandlePrefix + handle : null;

        if (segments.Length >= 2 && first.Equals(AppConsts.YouTubeChannelSegment, StringComparison.OrdinalIgnoreCase))
            return Regex.IsMatch(segments[1], AppConsts.YouTubeChannelIdPattern) ? $"{AppConsts.YouTubeChannelSegment}/{segments[1]}" : null;

        if (segments.Length >= 2 && (first.Equals(AppConsts.YouTubeCustomSegment, StringComparison.OrdinalIgnoreCase) || first.Equals(AppConsts.YouTubeUserSegment, StringComparison.OrdinalIgnoreCase)))
            return Name(segments[1], AppConsts.YouTubeLegacyNamePattern) is { } legacy ? $"{first.ToLowerInvariant()}/{legacy}" : null;

        if (!address && segments.Length == 1 && Regex.IsMatch(first, AppConsts.YouTubeChannelIdPattern))
            return $"{AppConsts.YouTubeChannelSegment}/{first}";

        return !address && segments.Length == 1 && Name(first, AppConsts.YouTubeHandlePattern) is { } bare ? AppConsts.StreamHandlePrefix + bare : null;
    }

    private static bool IsHandle(string value)
    {
        return value.StartsWith(AppConsts.StreamHandlePrefix, StringComparison.Ordinal);
    }

    private static string WithoutHandle(string value)
    {
        return IsHandle(value) ? value[1..] : value;
    }

    private static string? Name(string value, string pattern)
    {
        return Regex.IsMatch(value, pattern) ? value.ToLowerInvariant() : null;
    }
}
