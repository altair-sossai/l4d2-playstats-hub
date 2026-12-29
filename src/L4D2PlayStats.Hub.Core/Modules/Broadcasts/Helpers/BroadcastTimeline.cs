namespace L4D2PlayStats.Hub.Core.Modules.Broadcasts.Helpers;

public static class BroadcastTimeline
{
    public static double? PositionInSeconds(Broadcast broadcast, DateTime momentUtc)
    {
        var marks = broadcast.Marks.OrderBy(mark => mark.CapturedAtUtc).ToList();

        // Each time the stream opens again the video counts from another point, so the mark that serves a moment is the last one before it.
        var mark = marks.LastOrDefault(item => item.CapturedAtUtc <= momentUtc) ?? marks.FirstOrDefault();

        if (mark == null)
            return null;

        var elapsed = momentUtc - mark.CapturedAtUtc;

        return mark.PositionInSeconds + elapsed.TotalSeconds;
    }
}
