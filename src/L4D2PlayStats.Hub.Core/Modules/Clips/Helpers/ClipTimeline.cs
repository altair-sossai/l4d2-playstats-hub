using System.Text.Json;
using L4D2PlayStats.Hub.Core.Modules.Broadcasts.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models;
using L4D2PlayStats.Hub.Core.Modules.Live.Models.Events;

namespace L4D2PlayStats.Hub.Core.Modules.Clips.Helpers;

public static class ClipTimeline
{
    public static ClipCut? Cut(Clip clip, int adjustmentInSeconds)
    {
        if (BroadcastTimeline.PositionInSeconds(clip.Broadcast, clip.MomentAtUtc) is not { } position)
            return null;

        var moment = position + adjustmentInSeconds;
        var start = Math.Max(0, (int)Math.Floor(moment - clip.SecondsBefore));
        var end = (int)Math.Ceiling(moment + clip.SecondsAfter);

        return end <= start ? null : new ClipCut(clip.Broadcast.VideoId, moment, start, end);
    }

    public static IReadOnlyList<FeedItem> Feed(Clip clip)
    {
        if (clip.Feed == null)
            return [];

        var feed = JsonSerializer.Deserialize<ClipFeed>(clip.Feed) ?? new ClipFeed();
        var from = clip.MomentAtUtc.AddSeconds(-clip.SecondsBefore);
        var to = clip.MomentAtUtc.AddSeconds(clip.SecondsAfter);

        var messages = feed.Messages.Select(message => new LiveChatMessage(message, message.When)).Cast<FeedItem>();

        return
        [
            .. messages
                .Concat(feed.Events)
                .Where(item => item.When >= from && item.When <= to)
                .OrderBy(item => item.When)
        ];
    }

    public static string? Write(IReadOnlyCollection<FeedItem> items)
    {
        if (items.Count == 0)
            return null;

        var feed = new ClipFeed
        {
            Messages = [.. items.OfType<LiveChatMessage>().Select(ClipMessage.From)],
            Events = [.. items.OfType<GameEvent>()]
        };

        return JsonSerializer.Serialize(feed);
    }

    public static IReadOnlyList<ClipCamera> Camera(Clip clip)
    {
        if (clip.Camera == null)
            return [];

        var stretches = JsonSerializer.Deserialize<List<CameraStretch>>(clip.Camera) ?? [];

        return
        [
            .. stretches
                .GroupBy(stretch => stretch.CommunityId)
                .Select(group => new ClipCamera(group.Key, (int)Math.Round(group.Sum(stretch => Math.Max(0, Math.Min(stretch.To, clip.SecondsAfter) - Math.Max(stretch.From, -clip.SecondsBefore))))))
                .Where(camera => camera.Seconds > 0)
                .OrderByDescending(camera => camera.Seconds)
        ];
    }
}
