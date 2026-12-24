using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;

public static class BroadcastVideo
{
    public static int Width(BroadcastVideoQuality? quality)
    {
        return (quality ?? AppConsts.GameServerBroadcastDefaultVideoQuality) == BroadcastVideoQuality.Hd720 ? AppConsts.GameServerBroadcastHd720VideoWidth : AppConsts.GameServerBroadcastFullHd1080VideoWidth;
    }

    public static int Height(BroadcastVideoQuality? quality)
    {
        return (quality ?? AppConsts.GameServerBroadcastDefaultVideoQuality) == BroadcastVideoQuality.Hd720 ? AppConsts.GameServerBroadcastHd720VideoHeight : AppConsts.GameServerBroadcastFullHd1080VideoHeight;
    }

    public static int FramesPerSecond(BroadcastFramesPerSecond? framesPerSecond)
    {
        return (framesPerSecond ?? AppConsts.GameServerBroadcastDefaultFramesPerSecond) == BroadcastFramesPerSecond.Fps30 ? AppConsts.GameServerBroadcastFps30FramesPerSecond : AppConsts.GameServerBroadcastFps60FramesPerSecond;
    }

    public static int BitrateInKbps(int? bitrateInKbps, BroadcastVideoQuality? quality, BroadcastFramesPerSecond? framesPerSecond)
    {
        if (bitrateInKbps != null)
            return bitrateInKbps.Value;

        return (quality ?? AppConsts.GameServerBroadcastDefaultVideoQuality, framesPerSecond ?? AppConsts.GameServerBroadcastDefaultFramesPerSecond) switch
        {
            (BroadcastVideoQuality.Hd720, BroadcastFramesPerSecond.Fps30) => AppConsts.GameServerBroadcastHd720Fps30VideoBitrateInKbps,
            (BroadcastVideoQuality.Hd720, _) => AppConsts.GameServerBroadcastHd720Fps60VideoBitrateInKbps,
            (_, BroadcastFramesPerSecond.Fps30) => AppConsts.GameServerBroadcastFullHd1080Fps30VideoBitrateInKbps,
            _ => AppConsts.GameServerBroadcastFullHd1080Fps60VideoBitrateInKbps
        };
    }
}
