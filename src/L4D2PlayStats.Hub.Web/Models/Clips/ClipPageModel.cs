using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Settings;
using L4D2PlayStats.Hub.Core.Modules.Live.Enums;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class ClipPageModel(ClipPlayerModel player, ClipSettings settings)
{
    public Clip Clip { get; } = player.Clip;
    public ClipPlayerModel Player { get; } = player;
    public IReadOnlyList<FeedItem> Feed { get; } = ClipTimeline.Feed(player.Clip);
    public IReadOnlyList<ClipCamera> Camera { get; } = ClipTimeline.Camera(player.Clip);
    public int MaximumSecondsBefore { get; } = Math.Max(settings.MaximumSecondsBefore, player.Clip.SecondsBefore);
    public int MaximumSecondsAfter { get; } = Math.Max(settings.MaximumSecondsAfter, player.Clip.SecondsAfter);
    public bool Mine { get; init; }
    public int? BanReportId { get; init; }
    public IReadOnlyList<ClipPlayer> Accusable { get; init; } = [];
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
