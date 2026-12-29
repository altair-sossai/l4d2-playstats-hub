using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Attributes;

namespace L4D2PlayStats.Hub.Core.Modules.Settings.Models;

public class BroadcastSettings : INormalizable
{
    public string? YouTubeChannelUrl { get; set; }

    public string? YouTubeClientId { get; set; }

    [Secret]
    public string? YouTubeClientSecret { get; set; }

    [Secret]
    public string? YouTubeRefreshToken { get; set; }

    public bool MatchVideosShown { get; set; } = true;

    public int MatchVideoLeadInSeconds { get; set; } = AppConsts.DefaultMatchVideoLeadInSeconds;

    public int PositionAdjustmentInSeconds { get; set; }

    public void Normalize()
    {
        MatchVideoLeadInSeconds = Math.Clamp(MatchVideoLeadInSeconds, 0, AppConsts.MatchVideoLongestLeadInSeconds);
        PositionAdjustmentInSeconds = Math.Clamp(PositionAdjustmentInSeconds, -AppConsts.BroadcastLargestPositionAdjustmentInSeconds, AppConsts.BroadcastLargestPositionAdjustmentInSeconds);
    }
}
