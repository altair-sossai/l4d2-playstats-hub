using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Recordings.Models;
using L4D2PlayStats.Hub.Web.Helpers;

namespace L4D2PlayStats.Hub.Tests.Core.Recordings;

[TestClass]
public class RecordingLinksTests
{
    [TestMethod]
    [DataRow(RecordingLinkType.YouTube, "https://www.youtube.com/watch?v=abc", true)]
    [DataRow(RecordingLinkType.YouTube, "https://m.youtube.com/watch?v=abc", true)]
    [DataRow(RecordingLinkType.YouTube, "https://youtu.be/abc?t=600", true)]
    [DataRow(RecordingLinkType.YouTube, "https://www.twitch.tv/videos/1", false)]
    [DataRow(RecordingLinkType.Twitch, "https://www.twitch.tv/videos/123?t=1h2m3s", true)]
    [DataRow(RecordingLinkType.Twitch, "https://clips.twitch.tv/Clip", true)]
    [DataRow(RecordingLinkType.Twitch, "https://twitch.tv.example.com/videos/1", false)]
    [DataRow(RecordingLinkType.Kick, "https://KICK.com/channel/videos/1", true)]
    [DataRow(RecordingLinkType.Kick, "https://kick.example.com/video", false)]
    [DataRow(RecordingLinkType.Demo, "http://files.example.com/game.dem", true)]
    [DataRow(RecordingLinkType.Demo, "ftp://files.example.com/game.dem", false)]
    [DataRow(RecordingLinkType.Demo, "javascript:alert(1)", false)]
    public void TheWindowChecksTheAddressLikeTheServer(RecordingLinkType type, string url, bool valid)
    {
        var browser = Regex.IsMatch(url, $"^({RecordingLinkDisplay.Pattern(type)})$", RegexOptions.IgnoreCase);
        var error = RecordingLinks.Error([new RecordingLink(type, url)]);

        Assert.AreEqual(valid, browser);
        Assert.AreEqual(valid, error == null);
    }

    [TestMethod]
    public void ALinkWithoutAKnownTypeIsRefused()
    {
        Assert.AreEqual("Choose the type of the link.", RecordingLinks.Error([new RecordingLink((RecordingLinkType)9, "https://youtu.be/abc")]));
    }

    [TestMethod]
    public void AtMostFiveLinksAreAccepted()
    {
        var six = Enumerable.Range(1, 6).Select(number => new RecordingLink(RecordingLinkType.YouTube, $"https://youtu.be/{number}")).ToList();

        Assert.IsNull(RecordingLinks.Error(six[..5]));
        Assert.IsNotNull(RecordingLinks.Error(six));
    }

    [TestMethod]
    public void EmptyAndRepeatedLinksAreLeftOutAndTheTextsTrimmed()
    {
        var filled = RecordingLinks.Filled(
        [
            new RecordingLink(RecordingLinkType.Twitch, " https://www.twitch.tv/videos/1 ", " Caster "),
            new RecordingLink(RecordingLinkType.YouTube, "  ", "Nobody"),
            new RecordingLink(RecordingLinkType.Twitch, "https://www.twitch.tv/videos/1", "Again"),
            new RecordingLink(RecordingLinkType.Kick, "https://kick.com/caster", " ")
        ]);

        CollectionAssert.AreEqual(new[] { new RecordingLink(RecordingLinkType.Twitch, "https://www.twitch.tv/videos/1", "Caster"), new RecordingLink(RecordingLinkType.Kick, "https://kick.com/caster") }, filled);
    }
}
