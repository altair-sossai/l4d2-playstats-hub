using L4D2PlayStats.Hub.Core.Modules.Broadcasts;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Helpers;

namespace L4D2PlayStats.Hub.Tests.Core.Clips;

[TestClass]
public class ClipTimelineTests
{
    private static readonly DateTime Start = new(2026, 12, 29, 20, 0, 0, DateTimeKind.Utc);

    [TestMethod]
    public void TheCutIsCountedFromTheMarkOfTheBroadcast()
    {
        var clip = Clip(Start.AddSeconds(600), (Start, 5.5));
        var cut = ClipTimeline.Cut(clip, 0)!;

        Assert.AreEqual("video", cut.VideoId);
        Assert.AreEqual(605.5, cut.Moment);
        Assert.AreEqual(560, cut.Start);
        Assert.AreEqual(621, cut.End);
    }

    [TestMethod]
    public void AMomentUsesTheLastMarkBeforeIt()
    {
        var beforeTheRestart = Clip(Start.AddSeconds(100), (Start.AddSeconds(300), 250), (Start, 0));
        var afterTheRestart = Clip(Start.AddSeconds(310), (Start.AddSeconds(300), 250), (Start, 0));

        Assert.AreEqual(100, ClipTimeline.Cut(beforeTheRestart, 0)!.Moment);
        Assert.AreEqual(260, ClipTimeline.Cut(afterTheRestart, 0)!.Moment);
    }

    [TestMethod]
    public void AMomentBeforeTheFirstMarkStillHasAPosition()
    {
        var clip = Clip(Start.AddSeconds(-10), (Start, 100));

        Assert.AreEqual(90, ClipTimeline.Cut(clip, 0)!.Moment);
    }

    [TestMethod]
    public void TheCutNeverStartsBeforeTheVideoAndDoesNotExistWhenItEndsBeforeIt()
    {
        var atTheStart = Clip(Start.AddSeconds(20), (Start, 0));
        var beforeTheVideo = Clip(Start.AddSeconds(20), (Start, -60));
        var withoutMarks = Clip(Start);

        Assert.AreEqual(0, ClipTimeline.Cut(atTheStart, 0)!.Start);
        Assert.AreEqual(35, ClipTimeline.Cut(atTheStart, 0)!.End);
        Assert.IsNull(ClipTimeline.Cut(beforeTheVideo, 0));
        Assert.IsNull(ClipTimeline.Cut(withoutMarks, 0));
    }

    [TestMethod]
    [DataRow(4, 559, 619)]
    [DataRow(-4, 551, 611)]
    public void TheAdjustmentMovesTheWholeCut(int adjustment, int start, int end)
    {
        var clip = Clip(Start.AddSeconds(600), (Start, 0));
        var cut = ClipTimeline.Cut(clip, adjustment)!;

        Assert.AreEqual(start, cut.Start);
        Assert.AreEqual(end, cut.End);
    }

    [TestMethod]
    public void TheCameraCountsOnlyTheSecondsInsideTheClip()
    {
        var clip = Clip(Start, (Start, 0));

        clip.Camera = """[{"CommunityId":1,"From":-120,"To":-30},{"CommunityId":2,"From":-30,"To":10},{"CommunityId":1,"From":10,"To":60},{"CommunityId":3,"From":20,"To":60}]""";

        var camera = ClipTimeline.Camera(clip);

        Assert.HasCount(2, camera);
        Assert.AreEqual(2, camera[0].CommunityId);
        Assert.AreEqual(40, camera[0].Seconds);
        Assert.AreEqual(1, camera[1].CommunityId);
        Assert.AreEqual(20, camera[1].Seconds);
    }

    private static Clip Clip(DateTime moment, params (DateTime CapturedAt, double Position)[] marks)
    {
        return new Clip
        {
            MomentAtUtc = moment,
            SecondsBefore = 45,
            SecondsAfter = 15,
            Broadcast = new Broadcast
            {
                VideoId = "video",
                ServerName = "Server",
                Marks =
                [
                    .. marks.Select(mark => new BroadcastMark
                    {
                        CapturedAtUtc = mark.CapturedAt,
                        PositionInSeconds = mark.Position
                    })
                ]
            }
        };
    }
}
