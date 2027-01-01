namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string BroadcastAccountsApiRoute = "api/broadcast-accounts";
    public const string BroadcastSettingsApiRoute = "api/broadcast/settings";
    public const string BroadcastYouTubeTokenApiRoute = "api/broadcast/youtube-token";
    public const string BroadcastOnAirApiRoute = "api/broadcast/on-air";
    public const string BroadcastVideoIdPattern = @"\A[A-Za-z0-9_-]{6,20}\z";
    public const string BroadcastVideoIdInvalidMessage = "The video of the broadcast must be the identifier of a YouTube video.";
    public const string BroadcastTokenTempData = "BroadcastToken";
    public const string BroadcastKeySetting = "Stream__Hub__Key";
    public const string BroadcastGuideUrl = "https://github.com/altair-sossai/l4d2-match-stream#3-youtube";
    public const string YouTubeHttpClient = "YouTube";
    public const string YouTubeTokenUrl = "https://oauth2.googleapis.com/token";
    public const string YouTubeRefreshGrant = "refresh_token";
    public const int YouTubeTokenTimeoutInSeconds = 15;
    public const int YouTubeTokenRenewInMinutes = 5;
    public const string YouTubeSubscribeParameter = "sub_confirmation";
    public const string YouTubeSubscribeValue = "1";
    public const string YouTubePlayerApiUrl = "https://www.youtube.com/iframe_api";
    public const string YouTubeWatchUrl = "https://www.youtube.com/watch?v=";
    public const string YouTubeLiveThumbnailUrl = "https://i.ytimg.com/vi/{0}/maxresdefault_live.jpg";
    public const string YouTubeSmallLiveThumbnailUrl = "https://i.ytimg.com/vi/{0}/hqdefault_live.jpg";
    public const int YouTubeMissingThumbnailWidth = 120;
    public const string BroadcastVideoHiddenStorageKey = "liveBroadcastHidden";
    public const int BroadcastPlayerRetries = 3;
    public const int BroadcastPlayerRetryInMilliseconds = 60000;
    public const string BroadcastApiPolicy = "BroadcastApi";
    public const int BroadcastApiRequestsPerMinute = 60;
    public const string BroadcastUnauthorizedError = "Unauthorized";
    public const string ServerBroadcastValueInvalidMessage = "A value of the broadcast is not valid: the delay, the players, the seconds, the broadcasts per match and the video bitrate must be whole numbers, or empty, and who can watch, the video quality and the frames per second must be one of the choices.";
    public const string ServerBroadcastTitleTooLongMessage = "The title of the broadcast can have up to 100 characters.";
    public const string ServerBroadcastPlayersInvalidMessage = "The players needed to broadcast must be a whole number from 1 to 30, or empty.";
    public const string ServerBroadcastStartAfterInvalidMessage = "The seconds before the broadcast starts must be a whole number from 0 to 600, or empty.";
    public const string ServerBroadcastStopAfterInvalidMessage = "The seconds before the broadcast ends must be a whole number from 30 to 3600, or empty.";
    public const string ServerBroadcastMaximumPerMatchInvalidMessage = "The broadcasts per match must be a whole number from 1 to 10, or empty.";
    public const string ServerBroadcastDelayInvalidMessage = "The delay of the broadcast must be a whole number from 60 to 900 seconds, or empty.";
    public const string ServerBroadcastVideoBitrateInvalidMessage = "The video bitrate of the broadcast must be a whole number from 2000 to 20000 kbps, or empty.";
    public const int BroadcastEarliestPositionInSeconds = -86400;
    public const int BroadcastLatestPositionInSeconds = 172800;
    public const string BroadcastPositionInvalidMessage = "The position of the broadcast must be a number of seconds within the video.";
    public const int BroadcastOldestCaptureInHours = 48;
    public const int BroadcastCaptureAheadInMinutes = 5;
    public const string BroadcastCapturedAtInvalidMessage = "The moment of the broadcast must be within the last 48 hours.";
    public const int YouTubePlayerApiTimeoutInMilliseconds = 10000;
    public const string YouTubeStartParameter = "t";
}
