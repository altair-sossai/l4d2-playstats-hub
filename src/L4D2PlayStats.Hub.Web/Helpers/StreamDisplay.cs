using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Web.Helpers;

public static class StreamDisplay
{
    public static IReadOnlyList<StreamPlatform> Platforms { get; } = Enum.GetValues<StreamPlatform>();

    public static string ShortHandle(StreamChannelLink link)
    {
        var handle = link.Handle;

        return handle.Length <= AppConsts.StreamHandleMaxLength ? handle : handle[..(AppConsts.StreamHandleMaxLength - 1)] + AppConsts.StreamHandleEllipsis;
    }

    public static string Icon(StreamPlatform platform)
    {
        return AppConsts.StreamIconsPath + platform.ToString().ToLowerInvariant() + AppConsts.StreamIconExtension;
    }

    public static string? IconOf(string url)
    {
        return StreamLinks.PlatformOf(url) is { } platform ? Icon(platform) : null;
    }

    public static string Example(StreamPlatform platform)
    {
        return platform switch
        {
            StreamPlatform.YouTube => "youtube.com/@channel",
            StreamPlatform.Twitch => "twitch.tv/channel",
            StreamPlatform.Kick => "kick.com/channel",
            _ => "tiktok.com/@channel"
        };
    }

    public static string Request(StreamChannelRequest request)
    {
        return request switch
        {
            StreamChannelRequest.Add => "StreamRequest.Add",
            _ => "StreamRequest.Replace"
        };
    }

    public static string Status(StreamChannelStatus status)
    {
        return status switch
        {
            StreamChannelStatus.Waiting => "StreamStatus.Waiting",
            StreamChannelStatus.Approved => "StreamStatus.Approved",
            StreamChannelStatus.Hidden => "StreamStatus.Hidden",
            _ => "StreamStatus.Refused"
        };
    }

    public static string StatusStyle(StreamChannelStatus status)
    {
        return status switch
        {
            StreamChannelStatus.Waiting => "warning",
            StreamChannelStatus.Approved => "success",
            StreamChannelStatus.Hidden => "default",
            _ => "danger"
        };
    }
}
