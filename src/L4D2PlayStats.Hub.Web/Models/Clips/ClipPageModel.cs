using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class ClipPageModel(Clip clip, ClipSettings settings, int positionAdjustmentInSeconds, DateTime now)
{
    public Clip Clip { get; } = clip;
    public ClipCut? Cut { get; } = ClipTimeline.Cut(clip, positionAdjustmentInSeconds);
    public IReadOnlyList<FeedItem> Feed { get; } = ClipTimeline.Feed(clip);
    public IReadOnlyList<ClipCamera> Camera { get; } = ClipTimeline.Camera(clip);
    public bool Ready { get; } = clip.ReadyAtUtc <= now;
    public int ReadyInSeconds { get; } = Math.Max(0, (int)Math.Ceiling((clip.ReadyAtUtc - now).TotalSeconds));
    public int MaximumSecondsBefore { get; } = Math.Max(settings.MaximumSecondsBefore, clip.SecondsBefore);
    public int MaximumSecondsAfter { get; } = Math.Max(settings.MaximumSecondsAfter, clip.SecondsAfter);
    public bool Mine { get; init; }
    public TimeZoneInfo TimeZone { get; init; } = TimeZoneInfo.Utc;

    public IReadOnlyList<ClipPlayer> Team(LiveTeam team)
    {
        return [.. Clip.Players.Where(player => player.Team == team)];
    }

    public string? NameOf(long communityId)
    {
        return Clip.Players.FirstOrDefault(player => player.CommunityId == communityId)?.Name;
    }
}
