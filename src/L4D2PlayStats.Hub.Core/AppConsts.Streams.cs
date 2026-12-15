namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const int StreamChannelMaxLength = 100;
    public const int StreamChannelReasonMaxLength = 300;
    public const int StreamLinkInputMaxLength = 300;
    public const string StreamChannelsPath = "/channels";
    public const string StreamChannelsAdminPath = "/admin/channels";
    public const string StreamHandlePrefix = "@";
    public const string StreamLivePath = "/live";
    public const string YouTubeUrl = "https://www.youtube.com/";
    public const string TwitchUrl = "https://www.twitch.tv/";
    public const string KickUrl = "https://kick.com/";
    public const string TikTokUrl = "https://www.tiktok.com/@";
    public const string YouTubeChannelSegment = "channel";
    public const string YouTubeCustomSegment = "c";
    public const string YouTubeUserSegment = "user";
    public static readonly string[] YouTubeHosts = ["youtube.com", "www.youtube.com", "m.youtube.com"];
    public static readonly string[] TwitchHosts = ["twitch.tv", "www.twitch.tv", "m.twitch.tv"];
    public static readonly string[] KickHosts = ["kick.com", "www.kick.com"];
    public static readonly string[] TikTokHosts = ["tiktok.com", "www.tiktok.com", "m.tiktok.com"];
    public const string YouTubeShortHost = "youtu.be";
    public const string TwitchClipsHost = "clips.twitch.tv";
    public const string YouTubeHandlePattern = "^[A-Za-z0-9_.-]{3,30}$";
    public const string YouTubeChannelIdPattern = "^UC[A-Za-z0-9_-]{22}$";
    public const string YouTubeLegacyNamePattern = "^[A-Za-z0-9_.-]{1,100}$";
    public const string TwitchNamePattern = "^[A-Za-z0-9_]{2,25}$";
    public const string KickNamePattern = "^[A-Za-z0-9_-]{2,30}$";
    public const string TikTokNamePattern = "^[A-Za-z0-9_.]{2,24}$";
    public const string StreamChannelInvalidMessage = "This is not a link to a channel of the chosen platform.";
    public const string StreamChannelTakenMessage = "Another player already uses this channel.";
    public const string StreamChannelSameMessage = "This is already your channel.";
    public const string StreamChannelWaitingMessage = "This channel already has a request waiting for the administration.";
    public const string StreamChannelNotFoundMessage = "The channel was not found.";
    public const string StreamChannelNothingWaitingMessage = "This channel has no request waiting for the administration.";
    public const string StreamChannelNothingApprovedMessage = "You have no approved channel on this platform.";
    public const string StreamChannelAlreadyHiddenMessage = "This channel is already hidden.";
    public const string StreamChannelNotHiddenMessage = "This channel is not hidden.";
    public const string StreamChannelsBannedMessage = "You can no longer show your streaming channels.";
}
