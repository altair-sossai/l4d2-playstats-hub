using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Matches.Extensions;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Players.Services;

public class PlayerMatchService(HubDbContext dbContext) : IPlayerMatchService
{
    public async Task<List<int>> RecentMatchIdsAsync(int? seasonId, int? year, IReadOnlyCollection<long> communityIds, int recentMatches, CancellationToken cancellationToken = default)
    {
        if (communityIds.Count == 0 || recentMatches <= 0)
            return [];

        var ids = communityIds.ToList();

        var recent = await dbContext.Matches
            .AsNoTracking()
            .InPeriod(seasonId, year)
            .NewestFirst()
            .Take(recentMatches)
            .Select(m => new { m.Id, Present = m.Players.Any(p => (p.TeamA || p.TeamB || p.RageQuits > 0) && ids.Contains(p.CommunityId)) })
            .ToListAsync(cancellationToken);

        return [.. recent.Where(m => m.Present).Select(m => m.Id)];
    }

    public async Task<PlayerEncounters> EncountersAsync(long communityId, long otherId, CancellationToken cancellationToken = default)
    {
        var players = dbContext.MatchPlayers.AsNoTracking().TookPart();

        var matches = await players
            .Where(player => player.CommunityId == communityId)
            .Join(players.Where(player => player.CommunityId == otherId), player => player.MatchId, other => other.MatchId, (player, other) => new
            {
                player.Match!.LastFileDate,
                Together = (player.TeamA && other.TeamA) || (player.TeamB && other.TeamB),
                Against = (player.TeamA && other.TeamB) || (player.TeamB && other.TeamA)
            })
            .ToListAsync(cancellationToken);

        return new PlayerEncounters(matches.Count, matches.Count(match => match.Together), matches.Count(match => match.Against), matches.Count == 0 ? null : matches.Max(match => match.LastFileDate));
    }
}
