using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Settings;

public class ClipSettings : INormalizable
{
    public int SecondsBefore { get; set; } = AppConsts.DefaultClipSecondsBefore;
    public int SecondsAfter { get; set; } = AppConsts.DefaultClipSecondsAfter;
    public int MaximumSecondsBefore { get; set; } = AppConsts.DefaultClipMaximumSecondsBefore;
    public int MaximumSecondsAfter { get; set; } = AppConsts.DefaultClipMaximumSecondsAfter;
    public int CooldownInSeconds { get; set; } = AppConsts.DefaultClipCooldownInSeconds;
    public int MaximumPerMatch { get; set; } = AppConsts.DefaultClipMaximumPerMatch;
    public bool SpectatorsAllowed { get; set; } = true;
    public bool PublishedAtOnce { get; set; }
    public int AvailabilityMarginInSeconds { get; set; } = AppConsts.DefaultClipAvailabilityMarginInSeconds;

    public void Normalize()
    {
        MaximumSecondsBefore = Math.Clamp(MaximumSecondsBefore, AppConsts.ClipMinimumLengthInSeconds, AppConsts.ClipLongestSideInSeconds);
        MaximumSecondsAfter = Math.Clamp(MaximumSecondsAfter, 0, AppConsts.ClipLongestSideInSeconds);
        SecondsBefore = Math.Clamp(SecondsBefore, AppConsts.ClipMinimumLengthInSeconds, MaximumSecondsBefore);
        SecondsAfter = Math.Clamp(SecondsAfter, 0, MaximumSecondsAfter);
        CooldownInSeconds = Math.Clamp(CooldownInSeconds, 0, AppConsts.ClipLongestCooldownInSeconds);
        MaximumPerMatch = Math.Clamp(MaximumPerMatch, 0, AppConsts.ClipLargestMaximumPerMatch);
        AvailabilityMarginInSeconds = Math.Clamp(AvailabilityMarginInSeconds, 0, AppConsts.ClipLongestAvailabilityMarginInSeconds);
    }
}
