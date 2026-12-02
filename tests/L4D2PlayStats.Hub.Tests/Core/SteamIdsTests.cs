using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class SteamIdsTests
{
    [TestMethod]
    [DataRow("76561198000000001", 76561198000000001)]
    [DataRow(" 76561198000000001 ", 76561198000000001)]
    public void ASteamId64IsRead(string value, long expected)
    {
        Assert.IsTrue(SteamIds.TryParse(value, out var communityId));
        Assert.AreEqual(expected, communityId);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("abc")]
    [DataRow("123")]
    [DataRow("-76561198000000001")]
    [DataRow("76561197960265728")]
    [DataRow("99999999999999999999")]
    public void AnythingElseIsNotASteamId64(string? value)
    {
        Assert.IsFalse(SteamIds.TryParse(value, out _));
    }

    [TestMethod]
    public void TheAvatarIsServedByTheSite()
    {
        Assert.AreEqual("/avatar/76561198000000001", PlayerLinks.Avatar(76561198000000001));
    }
}
