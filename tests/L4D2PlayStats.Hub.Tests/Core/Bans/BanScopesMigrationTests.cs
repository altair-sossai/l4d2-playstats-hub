using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Bans.Enums;
using L4D2PlayStats.Hub.Tests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace L4D2PlayStats.Hub.Tests.Core.Bans;

[TestClass]
public class BanScopesMigrationTests
{
    private const string Before = "20261129001655_NameRequests";
    private const long Cheater = 76561198000000701;
    private const long Spammer = 76561198000000702;
    private const long Voter = 76561198000000703;
    private const long Administrator = 76561198000000704;

    [TestMethod]
    public async Task TheMigrationCopiesTheOldListsIntoTheBansAndKeepsTheOldTables()
    {
        using var database = new TestDatabase();

        if (!database.IsSqlite)
            Assert.Inconclusive("The data copy is checked with SQLite.");

        await using var dbContext = database.CreateContext();

        await dbContext.GetService<IMigrator>().MigrateAsync(Before);
        await FillAsync(dbContext);
        await dbContext.Database.MigrateAsync();

        var bans = await dbContext.Set<Ban>().AsNoTracking().OrderBy(ban => ban.CommunityId).ToListAsync();
        var tables = await dbContext.Database.SqlQueryRaw<string>("SELECT \"name\" AS \"Value\" FROM \"sqlite_master\" WHERE \"type\" = 'table' AND \"name\" IN ('ChatBans', 'CommunityVoterBlock')").ToListAsync();

        Assert.HasCount(3, bans);
        Assert.AreEqual(BanScopes.Servers, bans[0].Scopes);
        Assert.AreEqual("Wallhack", bans[0].Reason);
        Assert.AreEqual(BanScopes.SiteChat, bans[1].Scopes);
        Assert.AreEqual("Spammer", bans[1].Name);
        Assert.AreEqual("Flooding", bans[1].Reason);
        Assert.AreEqual(Administrator, bans[1].CreatedByCommunityId);
        Assert.AreEqual("Admin", bans[1].CreatedByName);
        Assert.AreEqual(new DateTime(2026, 11, 10, 12, 0, 0), bans[1].CreatedAtUtc);
        Assert.IsNull(bans[1].EndsAtUtc);
        Assert.IsNull(bans[1].LiftedAtUtc);
        Assert.AreEqual(BanScopes.CommunityVotes, bans[2].Scopes);
        Assert.AreEqual("Voter", bans[2].Name);
        Assert.AreEqual(Administrator, bans[2].CreatedByCommunityId);
        Assert.AreEqual(new DateTime(2026, 11, 11, 8, 30, 0), bans[2].CreatedAtUtc);
        Assert.HasCount(2, tables);
        Assert.AreEqual(0, await dbContext.Notifications.CountAsync());
    }

    [TestMethod]
    public async Task MigratingBackLeavesOnlyTheBansFromTheServers()
    {
        using var database = new TestDatabase();

        if (!database.IsSqlite)
            Assert.Inconclusive("The data copy is checked with SQLite.");

        await using var dbContext = database.CreateContext();

        await dbContext.GetService<IMigrator>().MigrateAsync(Before);
        await FillAsync(dbContext);
        await dbContext.Database.MigrateAsync();
        await dbContext.GetService<IMigrator>().MigrateAsync(Before);

        var bans = await dbContext.Database.SqlQueryRaw<long>("SELECT \"CommunityId\" AS \"Value\" FROM \"Bans\"").ToListAsync();
        var chat = await dbContext.Database.SqlQueryRaw<long>("SELECT \"CommunityId\" AS \"Value\" FROM \"ChatBans\"").ToListAsync();

        CollectionAssert.AreEqual(new[] { Cheater }, bans);
        CollectionAssert.AreEqual(new[] { Spammer }, chat);
    }

    private static async Task FillAsync(DbContext dbContext)
    {
        await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO \"Bans\" (\"CommunityId\", \"Reason\", \"Source\", \"CreatedAtUtc\", \"Attempts\") VALUES ({Cheater}, 'Wallhack', 1, '2026-11-01 10:00:00', 3)");
        await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO \"ChatBans\" (\"CommunityId\", \"Name\", \"Reason\", \"CreatedByCommunityId\", \"CreatedByName\", \"CreatedAtUtc\") VALUES ({Spammer}, 'Spammer', 'Flooding', {Administrator}, 'Admin', '2026-11-10 12:00:00')");
        await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO \"PlayerProfiles\" (\"CommunityId\", \"Name\", \"FirstSeenAtUtc\", \"LastSeenAtUtc\") VALUES ({Voter}, 'Voter', '2026-01-01 10:00:00', '2026-11-01 10:00:00')");
        await dbContext.Database.ExecuteSqlRawAsync($"INSERT INTO \"CommunityVoterBlock\" (\"CommunityId\", \"BlockedAtUtc\", \"BlockedBy\") VALUES ({Voter}, '2026-11-11 08:30:00', {Administrator})");
    }
}
