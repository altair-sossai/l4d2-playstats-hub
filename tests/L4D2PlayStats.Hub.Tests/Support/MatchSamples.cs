using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Matches;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace L4D2PlayStats.Hub.Tests.Support;

public static class MatchSamples
{
    public static async Task PlayAsync(this IServiceProvider services, DateTime when, long[] teamA, long[] teamB)
    {
        var dbContext = services.GetRequiredService<HubDbContext>();
        var season = await services.GetRequiredService<ISeasonService>().GetCurrentAsync();
        var server = await dbContext.GameServers.FirstOrDefaultAsync();

        if (server == null)
        {
            server = new GameServer { Name = "Matches", PublicId = "matches", KeyHash = "hash" };
            dbContext.GameServers.Add(server);
            await dbContext.SaveChangesAsync();
        }

        dbContext.Matches.Add(new Match
        {
            GameServerId = server.Id,
            SeasonId = season.Id,
            ConfigurationName = "zonemod",
            TeamSize = teamA.Length,
            FirstFileDate = when,
            LastFileDate = when,
            MapCount = 1,
            Players =
            [
                .. teamA.Select((id, order) => new MatchPlayer { CommunityId = id, Name = $"Player {id % 1000}", TeamA = true, Order = order }),
                .. teamB.Select((id, order) => new MatchPlayer { CommunityId = id, Name = $"Player {id % 1000}", TeamB = true, Order = order })
            ]
        });

        await dbContext.SaveChangesAsync();
    }
}
