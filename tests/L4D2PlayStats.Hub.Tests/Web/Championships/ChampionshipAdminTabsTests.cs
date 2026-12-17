using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using L4D2PlayStats.Hub.Tests.Support.Championships;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web.Championships;

[TestClass]
public partial class ChampionshipAdminTabsTests
{
    [TestMethod]
    public async Task TheTabsOfAChampionshipAreGroupedAndOnlyTheRowOfTheOpenGroupIsShown()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var admin = factory.Client(HubWebFactory.Administrator);

        var id = await CreateAsync(factory);
        var url = $"/admin/championships/{id}";
        var page = await admin.GetStringAsync($"{url}?tab=staff");

        CollectionAssert.AreEqual(new[] { "general", "registration", "competition", "game-day", "record" }, GroupLinks().Matches(page).Select(match => match.Groups[1].Value).ToArray());
        CollectionAssert.AreEqual(new[] { "general", "registration", "competition", "game-day" }, SubRows().Matches(page).Select(match => match.Groups[2].Value).ToArray());
        CollectionAssert.AreEqual(new[] { "game-day" }, SubRows().Matches(page).Where(match => !match.Groups[1].Value.Contains("hidden")).Select(match => match.Groups[2].Value).ToArray());
        CollectionAssert.AreEqual(new[] { "server", "anti-cheat", "staff", "broadcasts" }, TabsOf(page, "game-day"));
        CollectionAssert.AreEqual(new[] { "settings", "format", "images", "rules" }, TabsOf(page, "general"));
        Assert.MatchesRegex("<li role=\"presentation\" class=\"active\">\\s*<a [^>]*data-admin-tab-group=\"game-day\"", page);
        Assert.MatchesRegex("<li role=\"presentation\" class=\"active\">\\s*<a [^>]*data-admin-tab=\"staff\"", page);
        Assert.MatchesRegex("data-admin-tab=\"history\" data-admin-tab-in=\"record\" data-admin-tab-group=\"record\"", page);
        Assert.Contains("id=\"tab-staff\"", page);
        Assert.Contains("class=\"tab-pane active\" id=\"tab-staff\"", page);
        Assert.Contains("class=\"dropdown admin-tabs-more hidden\"", page);
    }

    [TestMethod]
    public async Task TheServerTheAntiCheatAndTheStaffEachHaveTheirOwnTab()
    {
        using var factory = await ChampionshipWeb.FactoryAsync();
        using var admin = factory.Client(HubWebFactory.Administrator);

        var id = await CreateAsync(factory);
        var url = $"/admin/championships/{id}";
        var page = await admin.GetStringAsync(url);

        var server = Pane(page, "server");
        var antiCheat = Pane(page, "anti-cheat");
        var staff = Pane(page, "staff");
        var format = Pane(page, "format");

        Assert.Contains($"action=\"{url}/server\"", server);
        Assert.Contains("id=\"TeamTagNames\"", server);
        Assert.DoesNotContain("AntiCheatRequired", server);
        Assert.DoesNotContain("staff-add-modal", server);
        Assert.Contains($"action=\"{url}/anti-cheat/required\"", antiCheat);
        Assert.Contains("id=\"AntiCheatRequired\"", antiCheat);
        Assert.Contains("anti-cheat-add-modal", antiCheat);
        Assert.Contains("staff-add-modal", staff);
        Assert.Contains("id=\"AutoLinkMatches\"", format);
        Assert.DoesNotContain("TeamTagNames", format);
        Assert.AreEqual(3, Regex.Count(SettingsForm(page), "class=\"admin-form-actions\""));
        Assert.Contains("<form class=\"tab-content\" method=\"post\"", page);
    }

    private static string[] TabsOf(string page, string group)
    {
        var row = Regex.Match(page, $"<ul [^>]*data-admin-tabs-of=\"{group}\">[\\s\\S]*?</ul>").Value;

        return Regex.Matches(row, "data-admin-tab=\"([^\"]+)\"").Select(match => match.Groups[1].Value).ToArray();
    }

    private static string Pane(string page, string key)
    {
        var start = page.IndexOf($"id=\"tab-{key}\"", StringComparison.Ordinal);

        Assert.IsGreaterThanOrEqualTo(0, start, key);

        var end = page.IndexOf("role=\"tabpanel\"", start, StringComparison.Ordinal);

        return end < 0 ? page[start..] : page[start..end];
    }

    private static string SettingsForm(string page)
    {
        var start = page.IndexOf("<div class=\"tab-content\">", StringComparison.Ordinal);
        var end = page.IndexOf("</form>", start, StringComparison.Ordinal);

        return page[start..end];
    }

    private static Task<int> CreateAsync(HubWebFactory factory)
    {
        return factory.RunAsync(async services =>
        {
            var championships = services.GetRequiredService<IChampionshipService>();
            var championship = await championships.CreateAsync("Cup", [new ChampionshipStageTemplate("Final", ChampionshipStageType.Knockout, 1, 0, 3, ChampionshipCampaignRule.Picks, ChampionshipSeeding.Seeds)], null);

            await championships.UpdateAsync(championship.Id, new ChampionshipSettingsForm { Name = "Cup", PlayersPerGame = 2, RosterSize = 2, DraftMethod = ChampionshipDraftMethod.Snake }, null);

            return championship.Id;
        });
    }

    [GeneratedRegex("<a [^>]*data-admin-tab-group=\"([^\"]+)\"")]
    private static partial Regex GroupLinks();

    [GeneratedRegex("<ul class=\"nav nav-pills admin-tabs admin-subtabs([^\"]*)\"[^>]*data-admin-tabs-of=\"([^\"]+)\"")]
    private static partial Regex SubRows();
}
