using L4D2PlayStats.Hub.Core.Modules.Administrators.Helpers;

namespace L4D2PlayStats.Hub.Tests.Core.Administrators;

[TestClass]
public class AdministratorFileParserTests
{
    private const long First = 76561197960265730;
    private const long Second = 76561197960265731;

    [TestMethod]
    public void TheLinesOfAdminsSimpleBecomeAdministratorsNamedByTheCommentAbove()
    {
        var file = AdministratorFileParser.Parse("//\n// https://wiki.alliedmods.net/Adding_Admins_(SourceMod)\n//\n\n// Alice\n\"STEAM_0:0:1\" \"99:z\"\n\n// Bob\r\n\"STEAM_0:1:1\" \"90:z\"\r\n");

        Assert.HasCount(2, file.Administrators);
        Assert.IsEmpty(file.Invalid);
        Assert.AreEqual(First, file.Administrators[0].CommunityId);
        Assert.AreEqual("Alice", file.Administrators[0].Name);
        Assert.AreEqual("z", file.Administrators[0].Flags);
        Assert.AreEqual(99, file.Administrators[0].Immunity);
        Assert.AreEqual(Second, file.Administrators[1].CommunityId);
        Assert.AreEqual("Bob", file.Administrators[1].Name);
        Assert.AreEqual(90, file.Administrators[1].Immunity);
    }

    [TestMethod]
    public void FlagsAreSortedAndRootLeavesOnlyRoot()
    {
        var file = AdministratorFileParser.Parse("[U:1:2] kjdcb // Alice\n76561197960265731 \"ABCZ\"");

        Assert.AreEqual("bcdjk", file.Administrators[0].Flags);
        Assert.AreEqual(0, file.Administrators[0].Immunity);
        Assert.AreEqual("Alice", file.Administrators[0].Name);
        Assert.AreEqual("z", file.Administrators[1].Flags);
        Assert.IsNull(file.Administrators[1].Name);
    }

    [TestMethod]
    public void GroupsAddressesNamesPasswordsAndUnknownFlagsAreLeftOut()
    {
        var file = AdministratorFileParser.Parse("\"STEAM_0:0:1\" \"@Full Admins\"\n\"!127.0.0.1\" \"99:z\"\n\"BAILOPAN\" \"abc\"\n\"STEAM_0:0:2\" \"abc\" \"secret\"\n\"STEAM_0:0:3\" \"xy\"\n\"STEAM_0:0:4\" \"101:z\"\n\"STEAM_0:0:5\"");

        Assert.IsEmpty(file.Administrators);
        Assert.HasCount(7, file.Invalid);
    }

    [TestMethod]
    public void ACommentIsOnlyTheNameOfTheLineRightBelowIt()
    {
        var file = AdministratorFileParser.Parse("// Alice\n\"STEAM_0:0:1\" \"z\"\n\"STEAM_0:1:1\" \"z\"");

        Assert.AreEqual("Alice", file.Administrators[0].Name);
        Assert.IsNull(file.Administrators[1].Name);
    }

    [TestMethod]
    [DataRow("// Admins\n//////////\n\"STEAM_0:0:1\" \"z\"")]
    [DataRow("// Alice\n//\n\"STEAM_0:0:1\" \"z\"")]
    [DataRow("// \"STEAM_0:1:16\" \"bce\" //example\n\"STEAM_0:0:1\" \"z\"")]
    [DataRow("// ---- ----\n\"STEAM_0:0:1\" \"z\" //")]
    public void DividersAndCommentedOutLinesAreNotNames(string text)
    {
        var file = AdministratorFileParser.Parse(text);

        Assert.HasCount(1, file.Administrators);
        Assert.IsNull(file.Administrators[0].Name);
    }
}
