using L4D2PlayStats.Hub.Core.Modules.Settings.Attributes;

namespace L4D2PlayStats.Hub.Core.Modules.Settings.Models;

public class BroadcastSettings
{
    public string? YouTubeChannelUrl { get; set; }

    public string? YouTubeClientId { get; set; }

    [Secret]
    public string? YouTubeClientSecret { get; set; }

    [Secret]
    public string? YouTubeRefreshToken { get; set; }
}
