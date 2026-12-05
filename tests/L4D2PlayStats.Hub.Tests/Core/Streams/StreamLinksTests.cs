using L4D2PlayStats.Hub.Core.Modules.Streams.Enums;
using L4D2PlayStats.Hub.Core.Modules.Streams.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Streams.Models;

namespace L4D2PlayStats.Hub.Tests.Core.Streams;

[TestClass]
public class StreamLinksTests
{
    [TestMethod]
    [DataRow(StreamPlatform.Twitch, "https://www.twitch.tv/GauleS", "gaules")]
    [DataRow(StreamPlatform.Twitch, "twitch.tv/gaules/videos", "gaules")]
    [DataRow(StreamPlatform.Twitch, "@Gaules", "gaules")]
    [DataRow(StreamPlatform.Kick, "https://kick.com/some-streamer", "some-streamer")]
    [DataRow(StreamPlatform.Kick, "kick.com/Some_Streamer?ref=x", "some_streamer")]
    [DataRow(StreamPlatform.YouTube, "https://www.youtube.com/@Player.One", "@player.one")]
    [DataRow(StreamPlatform.YouTube, "youtube.com/@player/live", "@player")]
    [DataRow(StreamPlatform.YouTube, "https://m.youtube.com/channel/UCabcdefghijklmnopqrstuv", "channel/UCabcdefghijklmnopqrstuv")]
    [DataRow(StreamPlatform.YouTube, "https://www.youtube.com/c/OldName", "c/oldname")]
    [DataRow(StreamPlatform.YouTube, "@handle", "@handle")]
    [DataRow(StreamPlatform.YouTube, "handle", "@handle")]
    [DataRow(StreamPlatform.TikTok, "https://www.tiktok.com/@player.one/live", "player.one")]
    [DataRow(StreamPlatform.TikTok, "@player_one", "player_one")]
    public void AChannelLinkIsReducedToTheChannel(StreamPlatform platform, string input, string expected)
    {
        Assert.IsTrue(StreamLinks.TryParse(platform, input, out var channel));
        Assert.AreEqual(expected, channel);
    }

    [TestMethod]
    [DataRow(StreamPlatform.Twitch, "https://kick.com/gaules")]
    [DataRow(StreamPlatform.Twitch, "https://evil.example/twitch.tv/gaules")]
    [DataRow(StreamPlatform.Twitch, "javascript:alert(1)")]
    [DataRow(StreamPlatform.Twitch, "")]
    [DataRow(StreamPlatform.Twitch, "two words")]
    [DataRow(StreamPlatform.Kick, "kick.com")]
    [DataRow(StreamPlatform.YouTube, "https://www.youtube.com/watch?v=abc")]
    [DataRow(StreamPlatform.YouTube, "https://youtu.be/abc")]
    [DataRow(StreamPlatform.YouTube, "twitch.tv")]
    [DataRow(StreamPlatform.TikTok, "https://www.tiktok.com/video/123")]
    public void AnythingElseIsRefused(StreamPlatform platform, string input)
    {
        Assert.IsFalse(StreamLinks.TryParse(platform, input, out _));
    }

    [TestMethod]
    public void TheLiveAddressOpensTheBroadcastWhereThePlatformHasOne()
    {
        Assert.AreEqual("https://www.youtube.com/@player/live", StreamLinks.LiveUrl(StreamPlatform.YouTube, "@player"));
        Assert.AreEqual("https://www.tiktok.com/@player/live", StreamLinks.LiveUrl(StreamPlatform.TikTok, "player"));
        Assert.AreEqual("https://www.twitch.tv/player", StreamLinks.LiveUrl(StreamPlatform.Twitch, "player"));
        Assert.AreEqual("https://kick.com/player", StreamLinks.LiveUrl(StreamPlatform.Kick, "player"));
        Assert.AreEqual("@player", StreamLinks.Text(StreamPlatform.TikTok, "player"));
    }

    [TestMethod]
    public void TheHandleIsTheNameOfTheChannelWithAnAt()
    {
        Assert.AreEqual("@player", StreamLinks.Handle("@player"));
        Assert.AreEqual("@player", StreamLinks.Handle("player"));
        Assert.AreEqual("@name", StreamLinks.Handle("c/name"));
        Assert.AreEqual("@UCabcdefghijklmnopqrstuv", StreamLinks.Handle("channel/UCabcdefghijklmnopqrstuv"));
        Assert.AreEqual("@player", new StreamChannelLink(StreamPlatform.TikTok, "player").Handle);
    }
}
