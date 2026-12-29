using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.GameModes;
using L4D2PlayStats.Hub.Core.Modules.Punishments;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;

namespace L4D2PlayStats.Hub.Tests.Core;

[TestClass]
public class MigrationTests
{
    private const string BeforePunishmentHistory = "AddGameServerDescription";
    private const string BeforeServerAdministrators = "PunishmentHistory";
    private const string BeforeChampionshipBroadcasts = "ChampionshipTeamTagNames";
    private const string BeforeChampionshipPickDeadlines = "ChampionshipGameLinks";
    private const string BeforeMinimumMapMinutes = "ChampionshipPickDeadlines";
    private const string BeforeBanReportClips = "MatchRecordingLinks";

    [TestMethod]
    public async Task TheMigrationsCreateTheWholeDatabase()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();

        await dbContext.Database.MigrateAsync();

        var pending = await dbContext.Database.GetPendingMigrationsAsync();

        Assert.IsEmpty(pending);
        Assert.AreEqual(0, await dbContext.GameServers.CountAsync());
        Assert.AreEqual(0, await dbContext.Matches.CountAsync());
        Assert.AreEqual(0, await dbContext.StatisticsFiles.CountAsync());
    }

    [TestMethod]
    public void TheMigrationsAreUpToDateWithTheModel()
    {
        using var database = new TestDatabase();
        using var dbContext = database.CreateContext();

        Assert.IsFalse(dbContext.Database.HasPendingModelChanges(), $"The model changed. Add a migration for {database.Provider}.");
    }

    [TestMethod]
    public async Task TheAdministratorsOfBeforeKeepTheirAccessToTheSite()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();
        var sql = dbContext.GetService<ISqlGenerationHelper>();

        await dbContext.GetService<IMigrator>().MigrateAsync(BeforeServerAdministrators);

        await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO {sql.DelimitIdentifier("Administrators")} ({sql.DelimitIdentifier("CommunityId")}, {sql.DelimitIdentifier("Name")}, {sql.DelimitIdentifier("AddedAtUtc")}) VALUES ({{0}}, {{1}}, {{2}})", StatisticsBuilder.PlayerA1, "Owner", new DateTime(2026, 8, 1));

        await dbContext.Database.MigrateAsync();

        var administrator = await dbContext.Administrators.AsNoTracking().SingleAsync();

        Assert.AreEqual(StatisticsBuilder.PlayerA1, administrator.CommunityId);
        Assert.IsTrue(administrator.SiteAccess);
        Assert.IsNull(administrator.ServerFlags);
        Assert.AreEqual(0, administrator.ServerImmunity);
    }

    [TestMethod]
    public async Task OldPunishmentsGetADateInsideTheirSeason()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();
        var sql = dbContext.GetService<ISqlGenerationHelper>();
        var seasonStart = new DateTime(2026, 9, 1);
        var seasonEnd = new DateTime(2026, 12, 1);
        var insideTheSeason = new DateTime(2026, 10, 15, 20, 30, 0);
        var afterTheSeason = new DateTime(2026, 12, 3, 10, 0, 0);

        await dbContext.GetService<IMigrator>().MigrateAsync(BeforePunishmentHistory);

        await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO {sql.DelimitIdentifier("Seasons")} ({sql.DelimitIdentifier("StartsAt")}, {sql.DelimitIdentifier("EndsAt")}) VALUES ({{0}}, {{1}})", seasonStart, seasonEnd);

        foreach (var created in new[] { insideTheSeason, afterTheSeason })
            await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO {sql.DelimitIdentifier("Punishments")} ({sql.DelimitIdentifier("SeasonId")}, {sql.DelimitIdentifier("CommunityId")}, {sql.DelimitIdentifier("Points")}, {sql.DelimitIdentifier("CreatedAtUtc")}) VALUES ((SELECT MAX({sql.DelimitIdentifier("Id")}) FROM {sql.DelimitIdentifier("Seasons")}), {{0}}, {{1}}, {{2}})", StatisticsBuilder.PlayerA1, 150, created);

        await dbContext.Database.MigrateAsync();

        var punishments = await dbContext.Punishments.AsNoTracking().OrderBy(p => p.Id).ToListAsync();

        Assert.HasCount(2, punishments);
        Assert.AreEqual(insideTheSeason, punishments[0].AppliesAtUtc);
        Assert.AreEqual(seasonStart.AddDays(1), punishments[1].AppliesAtUtc);
        Assert.IsTrue(punishments.All(p => p.Status == PunishmentStatus.Active && p.Points == 150 && p.CommunityId == StatisticsBuilder.PlayerA1));
    }

    [TestMethod]
    public async Task MigratingBackKeepsOnlyThePunishmentsInForceInsideASeason()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();
        var sql = dbContext.GetService<ISqlGenerationHelper>();
        var insideTheSeason = new DateTime(2026, 10, 15, 20, 30, 0);

        await dbContext.Database.MigrateAsync();

        await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO {sql.DelimitIdentifier("Seasons")} ({sql.DelimitIdentifier("StartsAt")}, {sql.DelimitIdentifier("EndsAt")}) VALUES ({{0}}, {{1}})", new DateTime(2026, 9, 1), new DateTime(2026, 12, 1));

        var seasonId = await dbContext.Seasons.Select(season => season.Id).SingleAsync();

        dbContext.Punishments.AddRange(
            new Punishment { CommunityId = StatisticsBuilder.PlayerA1, Points = 150, Reason = "In force", AppliesAtUtc = insideTheSeason, CreatedAtUtc = insideTheSeason },
            new Punishment { CommunityId = StatisticsBuilder.PlayerA1, Points = 70, Reason = "Revoked", AppliesAtUtc = insideTheSeason, CreatedAtUtc = insideTheSeason, Status = PunishmentStatus.Revoked },
            new Punishment { CommunityId = StatisticsBuilder.PlayerA1, Points = 30, Reason = "Before every season", AppliesAtUtc = new DateTime(2020, 1, 10), CreatedAtUtc = insideTheSeason });

        await dbContext.SaveChangesAsync();
        await dbContext.GetService<IMigrator>().MigrateAsync(BeforePunishmentHistory);

        var points = await dbContext.Database.SqlQueryRaw<int>($"SELECT {sql.DelimitIdentifier("Points")} AS {sql.DelimitIdentifier("Value")} FROM {sql.DelimitIdentifier("Punishments")}").ToListAsync();
        var seasons = await dbContext.Database.SqlQueryRaw<int>($"SELECT {sql.DelimitIdentifier("SeasonId")} AS {sql.DelimitIdentifier("Value")} FROM {sql.DelimitIdentifier("Punishments")}").ToListAsync();

        CollectionAssert.AreEqual(new[] { 150 }, points);
        CollectionAssert.AreEqual(new[] { seasonId }, seasons);
    }

    [TestMethod]
    public async Task TheLinkOfTheLiveStreamBecomesTheFirstBroadcastAndComesBackWhenMigratingBack()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();
        var sql = dbContext.GetService<ISqlGenerationHelper>();
        var now = new DateTime(2026, 12, 1);

        await dbContext.Database.MigrateAsync();

        dbContext.Championships.AddRange(
            new Championship { Name = "Cup", Slug = "cup", CreatedAtUtc = now, UpdatedAtUtc = now, Broadcasts = [new ChampionshipBroadcast { Title = "YouTube PT", Url = "https://www.youtube.com/@cup", Order = 2 }, new ChampionshipBroadcast { Title = "Official", Url = "https://www.Twitch.tv/cup", Order = 1 }] },
            new Championship { Name = "League", Slug = "league", CreatedAtUtc = now, UpdatedAtUtc = now, Broadcasts = [new ChampionshipBroadcast { Title = "Site", Url = "https://example.com/live", Order = 1 }] },
            new Championship { Name = "Quiet", Slug = "quiet", CreatedAtUtc = now, UpdatedAtUtc = now });

        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        await dbContext.GetService<IMigrator>().MigrateAsync(BeforeChampionshipBroadcasts);

        var links = await dbContext.Database.SqlQueryRaw<string>($"SELECT COALESCE({sql.DelimitIdentifier("StreamUrl")}, '') AS {sql.DelimitIdentifier("Value")} FROM {sql.DelimitIdentifier("Championships")} ORDER BY {sql.DelimitIdentifier("Id")}").ToListAsync();

        CollectionAssert.AreEqual(new[] { "https://www.Twitch.tv/cup", "https://example.com/live", "" }, links);

        await dbContext.Database.MigrateAsync();

        var broadcasts = await dbContext.ChampionshipBroadcasts.AsNoTracking().OrderBy(broadcast => broadcast.ChampionshipId).ToListAsync();

        CollectionAssert.AreEqual(new[] { "Twitch", "Live stream" }, broadcasts.Select(broadcast => broadcast.Title).ToArray());
        CollectionAssert.AreEqual(new[] { "https://www.Twitch.tv/cup", "https://example.com/live" }, broadcasts.Select(broadcast => broadcast.Url).ToArray());
        Assert.IsTrue(broadcasts.All(broadcast => broadcast.Order == 1));
        Assert.IsTrue(await dbContext.Championships.AllAsync(championship => championship.BroadcastMinutesBefore == 30));
    }

    [TestMethod]
    public async Task AChampionshipCreatedBeforeTheDeadlinesGetsThemTurnedOnWithSeventyTwoAndTwentyFourHours()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();
        var now = new DateTime(2026, 12, 1);

        await dbContext.Database.MigrateAsync();

        dbContext.Championships.Add(new Championship { Name = "Cup", Slug = "cup", CreatedAtUtc = now, UpdatedAtUtc = now, PickDeadlines = false, VetoHoursBefore = 5, PickHoursBefore = 1 });

        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        await dbContext.GetService<IMigrator>().MigrateAsync(BeforeChampionshipPickDeadlines);
        await dbContext.Database.MigrateAsync();

        var championship = await dbContext.Championships.AsNoTracking().SingleAsync();

        Assert.IsTrue(championship.PickDeadlines);
        Assert.AreEqual(72, championship.VetoHoursBefore);
        Assert.AreEqual(24, championship.PickHoursBefore);
    }

    [TestMethod]
    public async Task AGameModeRuleCreatedBeforeTheMinimumMinutesPerMapGetsThreeMinutes()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();

        await dbContext.Database.MigrateAsync();

        dbContext.GameModeRules.Add(new GameModeRule { Name = "4v4", MinimumMapMinutes = 10 });

        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        await dbContext.GetService<IMigrator>().MigrateAsync(BeforeMinimumMapMinutes);
        await dbContext.Database.MigrateAsync();

        var rule = await dbContext.GameModeRules.AsNoTracking().SingleAsync();

        Assert.AreEqual(3, rule.MinimumMapMinutes);
    }

    [TestMethod]
    public async Task TheRequestsAndTheirVotesStayWhenTheClipsArrive()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();
        var now = new DateTime(2026, 12, 1);

        await dbContext.Database.MigrateAsync();

        dbContext.Set<BanReport>().Add(new BanReport
        {
            CommunityId = StatisticsBuilder.PlayerA1,
            Reason = "Reason",
            CreatedAtUtc = now,
            Votes =
            [
                new BanReportVote
                {
                    VoterId = StatisticsBuilder.PlayerA1 + 1,
                    InFavor = true,
                    CreatedAtUtc = now
                }
            ]
        });

        await dbContext.SaveChangesAsync();
        dbContext.ChangeTracker.Clear();
        await dbContext.GetService<IMigrator>().MigrateAsync(BeforeBanReportClips);
        await dbContext.Database.MigrateAsync();

        var report = await dbContext.Set<BanReport>().AsNoTracking().Include(item => item.Votes).SingleAsync();

        Assert.HasCount(1, report.Votes);
        Assert.IsNull(report.ClipId);
    }

    [TestMethod]
    public async Task RunningTheMigrationsTwiceChangesNothing()
    {
        using var database = new TestDatabase();
        await using var dbContext = database.CreateContext();

        await dbContext.Database.MigrateAsync();
        await dbContext.Database.MigrateAsync();

        Assert.IsNotEmpty(await dbContext.Database.GetAppliedMigrationsAsync());
    }
}
