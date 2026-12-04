using System.Text.Json;
using L4D2PlayStats.Hub.Core;
using L4D2PlayStats.Hub.Core.Modules.Commands.Enums;
using L4D2PlayStats.Hub.Core.Modules.Commands.Helpers;

namespace L4D2PlayStats.Hub.Tests.Core.Commands;

[TestClass]
public class GameCommandsTests
{
    [TestMethod]
    public void TheFlagsAreTheSourceModFlags()
    {
        Assert.AreEqual(AppConsts.AdministratorFlagLetters, string.Concat(GameCommands.Flags.Select(flag => flag.Letter)));
    }

    [TestMethod]
    public void EveryCommandHasAKnownFlagAndAUniqueName()
    {
        var names = GameCommands.All.SelectMany(command => command.Aliases.Prepend(command.Name)).ToList();

        Assert.HasCount(names.Count, names.Distinct(StringComparer.OrdinalIgnoreCase));
        Assert.IsTrue(names.All(name => name.StartsWith('!') && !name.Contains(' ')));

        foreach (var command in GameCommands.All)
        {
            Assert.IsFalse(string.IsNullOrEmpty(command.Flags), command.Name);
            Assert.IsTrue(command.Flags.All(AppConsts.AdministratorFlagLetters.Contains), command.Name);
            Assert.IsFalse(string.IsNullOrWhiteSpace(command.Description), command.Name);
        }
    }

    [TestMethod]
    public void AnyOneOfTheFlagsOfACommandIsEnough()
    {
        var kick = GameCommands.Allowed("c").Select(command => command.Name).ToList();

        CollectionAssert.Contains(kick, "!kick");
        CollectionAssert.Contains(kick, "!votekick");
        CollectionAssert.DoesNotContain(kick, "!ban");
        CollectionAssert.Contains(GameCommands.Allowed("k").Select(command => command.Name).ToList(), "!voteban");
    }

    [TestMethod]
    public void RootAllowsEveryCommandAndNoFlagAllowsNone()
    {
        Assert.HasCount(GameCommands.All.Count, GameCommands.Allowed("z"));
        Assert.IsEmpty(GameCommands.Allowed(null));
        Assert.IsEmpty(GameCommands.Allowed("a"));
    }

    [TestMethod]
    [DataRow("!aac on", "!aac")]
    [DataRow("!fs", "!forcestart")]
    [DataRow("  !FM zonemod ", "!forcematch")]
    [DataRow("!ban <player> <minutes>", "!ban")]
    public void ACommandIsFoundByItsNameOrAlias(string text, string expected)
    {
        Assert.AreEqual(expected, GameCommands.Find(text)?.Name);
    }

    [TestMethod]
    [DataRow("!restartmap")]
    [DataRow("")]
    [DataRow(null)]
    public void AnUnknownCommandIsNotFound(string? text)
    {
        Assert.IsNull(GameCommands.Find(text));
    }

    [TestMethod]
    public void TheFlagsOfACommandComeInTheirOrder()
    {
        var flags = GameCommands.FlagsIn(GameCommands.Find("!voteban")!.Flags).Select(flag => flag.Letter);

        CollectionAssert.AreEqual(new[] { 'd', 'k' }, flags.ToArray());
    }

    [TestMethod]
    public void EveryArgumentOfTheTerminalHasADataSourceInItsScript()
    {
        var script = File.ReadAllText(Path.Combine(Root(), "src", "L4D2PlayStats.Hub.Web", "wwwroot", "js", "pages", "command-builder-terminal.js"));
        var missing = Enum.GetValues<GameCommandArgument>().Select(argument => JsonNamingPolicy.CamelCase.ConvertName(argument.ToString())).Where(name => !script.Contains($"        {name}: {{")).ToList();

        Assert.IsEmpty(missing, $"Arguments without a data source in command-builder-terminal.js: {string.Join(", ", missing)}");
    }

    private static string Root()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null && !File.Exists(Path.Combine(directory.FullName, "L4D2PlayStats.Hub.slnx")))
            directory = directory.Parent;

        Assert.IsNotNull(directory, "L4D2PlayStats.Hub.slnx not found");

        return directory.FullName;
    }
}
