using L4D2PlayStats.Hub.Core.Modules.Servers.Enums;

namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const int GameServerBroadcastMinDelayInSeconds = 60;
    public const int GameServerBroadcastMaxDelayInSeconds = 900;
    public const int GameServerBroadcastDefaultDelayInSeconds = 60;
    public const int GameServerBroadcastTitleMaxLength = 100;
    public const string GameServerBroadcastDefaultTitle = "{campaign} {score} | {server}";
    public const int GameServerBroadcastMinPlayers = 1;
    public const int GameServerBroadcastMaxPlayers = 30;
    public const int GameServerBroadcastDefaultPlayers = 4;
    public const int GameServerBroadcastMinStartAfterInSeconds = 0;
    public const int GameServerBroadcastMaxStartAfterInSeconds = 600;
    public const int GameServerBroadcastDefaultStartAfterInSeconds = 30;
    public const int GameServerBroadcastMinStopAfterInSeconds = 30;
    public const int GameServerBroadcastMaxStopAfterInSeconds = 3600;
    public const int GameServerBroadcastDefaultStopAfterInSeconds = 300;
    public const int GameServerBroadcastMinPerMatch = 1;
    public const int GameServerBroadcastMaxPerMatch = 10;
    public const int GameServerBroadcastDefaultPerMatch = 3;
    public const BroadcastVideoQuality GameServerBroadcastDefaultVideoQuality = BroadcastVideoQuality.FullHd1080;
    public const int GameServerBroadcastHd720VideoWidth = 1280;
    public const int GameServerBroadcastHd720VideoHeight = 720;
    public const int GameServerBroadcastFullHd1080VideoWidth = 1920;
    public const int GameServerBroadcastFullHd1080VideoHeight = 1080;
    public const BroadcastFramesPerSecond GameServerBroadcastDefaultFramesPerSecond = BroadcastFramesPerSecond.Fps60;
    public const int GameServerBroadcastFps30FramesPerSecond = 30;
    public const int GameServerBroadcastFps60FramesPerSecond = 60;
    public const int GameServerBroadcastMinVideoBitrateInKbps = 2000;
    public const int GameServerBroadcastMaxVideoBitrateInKbps = 20000;
    public const int GameServerBroadcastHd720Fps30VideoBitrateInKbps = 4000;
    public const int GameServerBroadcastHd720Fps60VideoBitrateInKbps = 6000;
    public const int GameServerBroadcastFullHd1080Fps30VideoBitrateInKbps = 8000;
    public const int GameServerBroadcastFullHd1080Fps60VideoBitrateInKbps = 12000;
    public const int GameServerBroadcastOnAirWindowInSeconds = 90;
    public const int BroadcastLargestPositionAdjustmentInSeconds = 60;
    public const int DefaultMatchVideoLeadInSeconds = 5;
    public const int MatchVideoLongestLeadInSeconds = 300;
    public const int BroadcastVideoIdMaxLength = 20;
    public const double BroadcastMarkToleranceInSeconds = 1;
    public const int BroadcastMaxMarks = 500;
}
