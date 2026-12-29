namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const string ClipsPath = "/clips";
    public const string ClipsMinePath = "/clips/mine";
    public const string ClipsAdminPath = "/admin/clips";
    public const int ClipDescriptionMaxLength = 300;
    public const int ClipRemovalReasonMaxLength = 300;
    public const int ClipMinimumLengthInSeconds = 5;
    public const int ClipLongestSideInSeconds = 300;
    public const int DefaultClipSecondsBefore = 45;
    public const int DefaultClipSecondsAfter = 15;
    public const int DefaultClipMaximumSecondsBefore = 120;
    public const int DefaultClipMaximumSecondsAfter = 60;
    public const int DefaultClipCooldownInSeconds = 60;
    public const int DefaultClipMaximumPerMatch = 10;
    public const int DefaultClipAvailabilityMarginInSeconds = 30;
    public const int ClipLongestCooldownInSeconds = 3600;
    public const int ClipLargestMaximumPerMatch = 100;
    public const int ClipLongestAvailabilityMarginInSeconds = 600;
    public const int ClipCameraMaxStretches = 600;
    public const string ClipNotFoundMessage = "The clip was not found.";
    public const string ClipInBanRequestMessage = "This clip is in an open ban request. You can change it or delete it when the request is closed.";
    public const string ClipTooShortMessage = "The clip is too short: choose more seconds before or after the moment.";
}
