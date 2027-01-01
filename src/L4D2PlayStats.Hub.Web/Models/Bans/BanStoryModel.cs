using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Core.Modules.Bans.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Web.Models.Clips;

namespace L4D2PlayStats.Hub.Web.Models.Bans;

public class BanStoryModel(BanStory story, DateTime now)
{
    public BanStory Story { get; } = story;
    public DateTime Now { get; } = now;
    public required string Name { get; init; }
    public string? Campaign { get; init; }
    public ClipPlayerModel? Video { get; init; }
    public bool Mine { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }

    public Ban Ban => Story.Ban;
    public BanStatus Status { get; } = story.Ban.Status(now);

    /// <summary>A match that nobody broadcast, different from a ban that did not come from a match.</summary>
    public bool NotBroadcast => Video == null && (Story.Abandon != null || Story.Incident != null);
}
