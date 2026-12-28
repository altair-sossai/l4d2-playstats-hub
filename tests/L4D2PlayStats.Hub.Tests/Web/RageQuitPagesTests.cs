using System.Text.Json;
using System.Text.RegularExpressions;
using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Web;

[TestClass]
public class RageQuitPagesTests
{
    private const string Label = "label-rage-quit";
    private const string Tile = "streak-rage-quit";

    [TestMethod]
    public async Task ThePagesShowWhoLeftTheMatch()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var quitter = await UploadMatchAsync(factory);
        var matchId = await factory.RunAsync(services => services.GetRequiredService<HubDbContext>().Matches.Select(match => match.Id).SingleAsync());

        var list = await client.GetStringAsync("/matches");
        var details = await client.GetStringAsync($"/matches/{matchId}");
        var player = await client.GetStringAsync($"/player/{quitter}");
        var other = await client.GetStringAsync($"/player/{StatisticsBuilder.PlayerA1}");

        Assert.AreEqual(1, Regex.Count(list, Label));
        Assert.AreEqual(1, Regex.Count(details, Label));
        Assert.AreEqual(1, Regex.Count(player, Label));
        Assert.Contains($"/matches/{matchId}", player);
        Assert.Contains(Tile, player);
        Assert.DoesNotContain("streak-tile streak-loss", player);
        Assert.DoesNotContain(Tile, other);
    }

    [TestMethod]
    public async Task ThePublicApiTellsARageQuitFromALoss()
    {
        using var factory = new HubWebFactory();
        using var client = factory.Client();

        var quitter = await UploadMatchAsync(factory);
        using var details = JsonDocument.Parse(await client.GetStringAsync($"/api/v1/players/{quitter}"));
        var statistics = details.RootElement.GetProperty("ranking").GetProperty("statistics");

        Assert.AreEqual("RageQuit", details.RootElement.GetProperty("matchHistory")[0].GetString());
        Assert.AreEqual(1, details.RootElement.GetProperty("recentMatches").GetArrayLength());
        Assert.AreEqual(1, statistics.GetProperty("losses").GetInt32());
        Assert.AreEqual(1, statistics.GetProperty("rageQuits").GetInt32());
    }

    private static async Task<long> UploadMatchAsync(HubWebFactory factory)
    {
        await factory.CompleteSetupAsync();

        var credentials = await factory.CreateServerAsync();
        using var server = factory.ServerClient(credentials);

        var now = DateTime.UtcNow;
        var night = new DateTime(now.Year, now.Month, Math.Min(now.Day, 20), 12, 0, 0);
        var quitter = StatisticsBuilder.Sample().Survivors('B')[0];

        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m1_highway", night, 1, 300, 200));
        await HubWebFactory.UploadAsync(server, StatisticsBuilder.Map("c2m2_fairgrounds", night.AddMinutes(15), 2, 600, 500).WithoutPlayer(quitter));

        return quitter;
    }
}
