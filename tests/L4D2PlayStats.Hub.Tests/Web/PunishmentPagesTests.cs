using System.Globalization;
using System.Net;
using System.Text.Json;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Punishments;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Core.Modules.Ranking.Services.Contracts;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebConsts = L4D2PlayStats.Hub.Web.AppConsts;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class PunishmentPagesTests
{
    private const string Admin = "/admin/punishments";
    private const string Reason = "Left the match <b>on purpose</b>";
    private static readonly string PlayerPage = $"/player/{StatisticsBuilder.PlayerA1}";

    [TestMethod]
    public async Task TheAdministrationPunishesEditsRevokesHidesAndDeletes()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);
        using var visitor = factory.Client();

        var empty = await administrator.GetStringAsync(Admin);
        var before = await ExperienceAsync(factory);

        Assert.Contains("Nobody is punished.", empty);
        Assert.DoesNotContain("href=\"#punishments\"", await visitor.GetStringAsync(PlayerPage));

        var saved = await SaveAsync(administrator, null, 30);
        var punishment = await SingleAsync(factory);
        var list = await administrator.GetStringAsync(Admin);
        var page = await visitor.GetStringAsync(PlayerPage);

        Assert.AreEqual(HttpStatusCode.Redirect, saved.StatusCode);
        Assert.AreEqual(Admin, saved.Headers.Location!.OriginalString);
        Assert.AreEqual(30, punishment.Points);
        Assert.AreEqual(Reason, punishment.Reason);
        Assert.AreEqual(HubWebFactory.Administrator, punishment.CreatedByCommunityId);
        Assert.AreEqual(Math.Max(0, before - 30), await ExperienceAsync(factory));
        Assert.Contains("-30 XP", list);
        Assert.Contains($"id=\"punishment-details-{punishment.Id}\"", list);
        Assert.Contains("href=\"#punishments\"", page);
        Assert.Contains("id=\"punishments\"", page);
        Assert.Contains("Left the match &lt;b&gt;on purpose&lt;/b&gt;", page);
        Assert.Contains("-30 XP taken by the punishments in force", page);
        Assert.DoesNotContain("data-punishment-edit", page);
        Assert.DoesNotContain("/admin/punishments?add=", page);
        Assert.Contains($"/admin/punishments?add={StatisticsBuilder.PlayerA1}", await administrator.GetStringAsync(PlayerPage));

        await SaveAsync(administrator, punishment.Id, 20);

        var edited = await SingleAsync(factory);

        Assert.AreEqual(20, edited.Points);
        Assert.AreEqual(HubWebFactory.Administrator, edited.UpdatedByCommunityId);
        Assert.AreEqual(Math.Max(0, before - 20), await ExperienceAsync(factory));

        await RemoveAsync(administrator, "revoke", punishment.Id, "The player apologized");

        var revoked = await visitor.GetStringAsync(PlayerPage);

        Assert.AreEqual(PunishmentStatus.Revoked, (await SingleAsync(factory)).Status);
        Assert.AreEqual(before, await ExperienceAsync(factory));
        Assert.Contains("href=\"#punishments\"", revoked);
        Assert.Contains("The player apologized", revoked);
        Assert.Contains("-0 XP taken by the punishments in force", revoked);

        await RemoveAsync(administrator, "hide", punishment.Id, null);

        Assert.AreEqual(PunishmentStatus.Hidden, (await SingleAsync(factory)).Status);
        Assert.DoesNotContain("href=\"#punishments\"", await visitor.GetStringAsync(PlayerPage));
        Assert.Contains("href=\"#punishments\"", await administrator.GetStringAsync(PlayerPage));
        Assert.Contains($"id=\"punishment-details-{punishment.Id}\"", await administrator.GetStringAsync($"{Admin}?tab=removed"));

        await RemoveAsync(administrator, "delete", punishment.Id, null);

        Assert.AreEqual(0, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Punishments.CountAsync()));
        Assert.DoesNotContain("href=\"#punishments\"", await administrator.GetStringAsync(PlayerPage));
    }

    [TestMethod]
    public async Task AWrongPunishmentIsRefusedWithAMessage()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var future = await PostAsync(administrator, "save", new Dictionary<string, string> { ["communityId"] = StatisticsBuilder.PlayerA1.ToString(), ["points"] = "30", ["reason"] = Reason, ["appliesAt"] = FixedClockHubWebFactory.Now.AddDays(2).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) });
        var noReason = await PostAsync(administrator, "save", new Dictionary<string, string> { ["communityId"] = StatisticsBuilder.PlayerA1.ToString(), ["points"] = "30", ["reason"] = " ", ["appliesAt"] = Yesterday() });
        var unknownMatch = await PostAsync(administrator, "save", new Dictionary<string, string> { ["communityId"] = StatisticsBuilder.PlayerA1.ToString(), ["points"] = "30", ["reason"] = Reason, ["appliesAt"] = Yesterday(), ["matchId"] = "987654" });
        var missing = await PostAsync(administrator, "revoke", new Dictionary<string, string> { ["id"] = "987654" });

        Assert.AreEqual(HttpStatusCode.Redirect, future.StatusCode);
        Assert.AreEqual(HttpStatusCode.Redirect, noReason.StatusCode);
        Assert.AreEqual(HttpStatusCode.Redirect, unknownMatch.StatusCode);
        Assert.AreEqual(HttpStatusCode.Redirect, missing.StatusCode);
        Assert.AreEqual(0, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Punishments.CountAsync()));
    }

    [TestMethod]
    public async Task APresetReasonIsSavedInTheLanguageOfTheAdministrator()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        var saved = await PostAsync(administrator, "save", new Dictionary<string, string> { ["communityId"] = StatisticsBuilder.PlayerA1.ToString(CultureInfo.InvariantCulture), ["points"] = "30", ["reasonChoice"] = WebConsts.PunishmentReasons[1], ["reason"] = "ignored", ["appliesAt"] = Yesterday() });

        Assert.AreEqual(HttpStatusCode.Redirect, saved.StatusCode);
        Assert.AreEqual(WebConsts.PunishmentReasons[1], (await SingleAsync(factory)).Reason);
        Assert.Contains($"<option value=\"{WebConsts.PunishmentReasonOther}\">", await administrator.GetStringAsync(Admin));
    }

    [TestMethod]
    public async Task APlayerIsChosenFromTheMatchesOfTheSite()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);

        using var matches = JsonDocument.Parse(await administrator.GetStringAsync($"{Admin}/matches"));
        var match = matches.RootElement.GetProperty("matches")[0];
        var matchId = match.GetProperty("id").GetInt32();

        using var players = JsonDocument.Parse(await administrator.GetStringAsync($"{Admin}/matches/{matchId}/players"));
        var ids = players.RootElement.GetProperty("players").EnumerateArray().Select(player => player.GetProperty("communityId").GetString()).ToList();

        Assert.AreEqual(1, matches.RootElement.GetProperty("total").GetInt32());
        Assert.StartsWith($"#{matchId} · ", match.GetProperty("label").GetString());
        Assert.IsFalse(string.IsNullOrEmpty(match.GetProperty("appliesAt").GetString()));
        Assert.Contains(StatisticsBuilder.PlayerA1.ToString(CultureInfo.InvariantCulture), ids);
        Assert.AreEqual(ids.Count, players.RootElement.GetProperty("total").GetInt32());
        Assert.AreEqual(HttpStatusCode.NotFound, (await administrator.GetAsync($"{Admin}/matches/{matchId + 1000}/players")).StatusCode);
    }

    [TestMethod]
    public async Task AMatchDatedAfterNowGivesAPunishmentDateThatCanBeSaved()
    {
        using var factory = await CreateAsync();
        using var administrator = factory.Client(HubWebFactory.Administrator);
        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c5m1_waterfront", FixedClockHubWebFactory.Now.AddHours(3), 1, 300, 200));

        using var matches = JsonDocument.Parse(await administrator.GetStringAsync($"{Admin}/matches"));
        var appliesAt = matches.RootElement.GetProperty("matches")[0].GetProperty("appliesAt").GetString()!;
        var saved = await PostAsync(administrator, "save", new Dictionary<string, string> { ["communityId"] = StatisticsBuilder.PlayerA1.ToString(CultureInfo.InvariantCulture), ["points"] = "30", ["reason"] = Reason, ["appliesAt"] = appliesAt });

        Assert.AreEqual(2, matches.RootElement.GetProperty("total").GetInt32());
        Assert.AreEqual(HttpStatusCode.Redirect, saved.StatusCode);
        Assert.AreEqual(1, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Punishments.CountAsync()));
    }

    [TestMethod]
    public async Task OnlyTheAdministratorsReachThePunishments()
    {
        using var factory = await CreateAsync();
        using var player = factory.Client(HubWebFactory.Player);
        using var visitor = factory.Client();

        var token = HubWebFactory.Token(await player.GetStringAsync("/notifications"));
        var fields = new Dictionary<string, string> { [HubWebFactory.TokenField] = token, ["id"] = "1", ["communityId"] = StatisticsBuilder.PlayerA1.ToString(), ["points"] = "30", ["reason"] = Reason, ["appliesAt"] = Yesterday() };

        Assert.AreEqual(HttpStatusCode.Forbidden, (await player.GetAsync(Admin)).StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, (await player.GetAsync($"{Admin}/matches")).StatusCode);
        Assert.AreEqual(HttpStatusCode.Forbidden, (await player.GetAsync($"{Admin}/matches/1/players")).StatusCode);
        Assert.AreNotEqual(HttpStatusCode.OK, (await visitor.GetAsync(Admin)).StatusCode);

        foreach (var action in new[] { "save", "revoke", "hide", "delete" })
            Assert.AreEqual(HttpStatusCode.Forbidden, (await player.PostAsync($"{Admin}/{action}", new FormUrlEncodedContent(fields))).StatusCode, action);

        Assert.AreEqual(0, await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Punishments.CountAsync()));
    }

    private static async Task<HubWebFactory> CreateAsync()
    {
        var factory = new FixedClockHubWebFactory();

        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        var night = FixedClockHubWebFactory.Now.Date.AddDays(-1).AddHours(12);

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", night.AddMinutes(15), 2, 600, 500));

        return factory;
    }

    private static Task<HttpResponseMessage> SaveAsync(HttpClient administrator, int? id, int points)
    {
        var fields = new Dictionary<string, string> { ["points"] = points.ToString(CultureInfo.InvariantCulture), ["reason"] = Reason, ["appliesAt"] = Yesterday(), ["returnUrl"] = Admin };

        if (id == null)
            fields["communityId"] = StatisticsBuilder.PlayerA1.ToString(CultureInfo.InvariantCulture);
        else
            fields["id"] = id.Value.ToString(CultureInfo.InvariantCulture);

        return PostAsync(administrator, "save", fields);
    }

    private static Task<HttpResponseMessage> RemoveAsync(HttpClient administrator, string action, int id, string? reason)
    {
        return PostAsync(administrator, action, new Dictionary<string, string> { ["id"] = id.ToString(CultureInfo.InvariantCulture), ["reason"] = reason ?? string.Empty, ["returnUrl"] = Admin });
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient administrator, string action, Dictionary<string, string> fields)
    {
        return HubWebFactory.PostFormAsync(administrator, Admin, $"{Admin}/{action}", fields);
    }

    private static Task<Punishment> SingleAsync(HubWebFactory factory)
    {
        return factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Punishments.AsNoTracking().SingleAsync());
    }

    private static async Task<decimal> ExperienceAsync(HubWebFactory factory)
    {
        var ranking = await factory.RunAsync(services => services.GetRequiredService<IRankingService>().CurrentAsync());

        return ranking.Single(player => player.CommunityId == StatisticsBuilder.PlayerA1).Experience;
    }

    private static string Yesterday()
    {
        return FixedClockHubWebFactory.Now.AddDays(-1).ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture);
    }
}
