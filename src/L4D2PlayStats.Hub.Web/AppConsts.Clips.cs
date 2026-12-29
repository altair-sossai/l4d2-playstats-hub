using CoreConsts = L4D2PlayStats.Hub.Core.AppConsts;

namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string ClipsUrl = CoreConsts.ClipsPath;
    public const string ClipsMineUrl = CoreConsts.ClipsMinePath;
    public const string ClipsAdminUrl = CoreConsts.ClipsAdminPath;
    public const string ClipsApiRoute = "api/clips";
    public const string ClipsMineRoute = "mine";
    public const int ClipsPageSize = 12;
    public const int ClipsAdminPageSize = 20;
    public const int PlayerClipsCount = 6;
    public const string ClipsTabAnchor = "clips";
    public const string ClipsListTab = "clips";
    public const string ClipsSettingsTab = "settings";
    public const string ClipPlayerInvalidMessage = "The clip needs the SteamID64 of a player.";
    public const string ClipTeamInvalidMessage = "The clip needs the team of the player in the game.";
    public const int ClipPlayerCheckInMilliseconds = 250;
    public const int ClipSeekToleranceInSeconds = 3;
    public const int ClipPrepareIntervalInSeconds = 5;
    public const string ClipOffsetFormat = "+0 s;-0 s;0 s";
}
