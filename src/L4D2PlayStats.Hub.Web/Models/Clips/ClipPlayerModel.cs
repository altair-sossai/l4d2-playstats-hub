using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;

namespace L4D2PlayStats.Hub.Web.Models.Clips;

public class ClipPlayerModel(Clip clip, int positionAdjustmentInSeconds, DateTime now)
{
    public Clip Clip { get; } = clip;
    public ClipCut? Cut { get; } = ClipTimeline.Cut(clip, positionAdjustmentInSeconds);
    public bool Ready { get; } = clip.ReadyAtUtc <= now;
    public int ReadyInSeconds { get; } = Math.Max(0, (int)Math.Ceiling((clip.ReadyAtUtc - now).TotalSeconds));
}
