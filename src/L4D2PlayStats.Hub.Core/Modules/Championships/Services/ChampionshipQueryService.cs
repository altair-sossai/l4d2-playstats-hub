using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services;

public class ChampionshipQueryService(HubDbContext dbContext, IPlayerNameService playerNames) : IChampionshipQueryService
{
    public async Task<Dictionary<long, PlayerProfile>> ProfilesAsync(Championship championship, CancellationToken cancellationToken = default)
    {
        var ids = championship.Participants.Select(participant => participant.CommunityId)
            .Concat(championship.Teams.SelectMany(team => team.Members).Select(member => member.CommunityId))
            .Distinct()
            .ToList();

        return await dbContext.PlayerProfiles.AsNoTracking().Where(profile => ids.Contains(profile.CommunityId)).ToDictionaryAsync(profile => profile.CommunityId, cancellationToken);
    }

    public Task<Dictionary<long, string>> NamesAsync(IReadOnlyCollection<long> communityIds, CancellationToken cancellationToken = default)
    {
        return playerNames.NamesWithAdministratorsAsync(communityIds, cancellationToken);
    }

    public async Task<List<ChampionshipPlayerStatistics>> StatisticsAsync(Championship championship, CancellationToken cancellationToken = default)
    {
        var matchIds = championship.Stages.SelectMany(stage => stage.Series).SelectMany(series => series.Games).Where(game => game.IsPlayed && game.MatchId != null).Select(game => game.MatchId!.Value).Distinct().ToList();
        var teams = championship.Teams.SelectMany(team => team.Members.Select(member => (member.CommunityId, TeamId: team.Id))).ToDictionary(pair => pair.CommunityId, pair => pair.TeamId);

        if (matchIds.Count == 0 || teams.Count == 0)
            return [];

        var ids = teams.Keys.ToList();
        var rows = await dbContext.MatchPlayers.AsNoTracking().Where(player => matchIds.Contains(player.MatchId) && ids.Contains(player.CommunityId) && (player.TeamA || player.TeamB)).ToListAsync(cancellationToken);
        var result = new Dictionary<long, ChampionshipPlayerStatistics>();

        foreach (var row in rows)
        {
            if (!result.TryGetValue(row.CommunityId, out var statistics))
            {
                statistics = new ChampionshipPlayerStatistics { CommunityId = row.CommunityId, TeamId = teams[row.CommunityId], Name = row.Name };
                result[row.CommunityId] = statistics;
            }

            statistics.Games++;

            if (row.Win)
                statistics.Wins++;

            if (row.Loss)
                statistics.Losses++;

            statistics.RageQuits += row.RageQuits;

            statistics.Totals.Add(row);
        }

        return result.Values.OrderByDescending(statistics => statistics.Totals.MvpSiDamage + statistics.Totals.MvpCommon).ThenByDescending(statistics => statistics.Totals.SiDamage).ToList();
    }

    public Task<ChampionshipMatchLink?> MatchLinkAsync(int matchId, CancellationToken cancellationToken = default)
    {
        return MatchGameAsync(matchId, dbContext.Championships.Where(championship => championship.Status != ChampionshipStatus.Draft), cancellationToken);
    }

    // A game holds its match in a draft championship too, so whoever deletes matches has to see it there.
    public Task<ChampionshipMatchLink?> MatchGameAsync(int matchId, CancellationToken cancellationToken = default)
    {
        return MatchGameAsync(matchId, dbContext.Championships, cancellationToken);
    }

    private Task<ChampionshipMatchLink?> MatchGameAsync(int matchId, IQueryable<Championship> championships, CancellationToken cancellationToken)
    {
        return dbContext.ChampionshipGames.AsNoTracking()
            .Where(game => game.MatchId == matchId)
            .Join(dbContext.ChampionshipSeries, game => game.SeriesId, series => series.Id, (game, series) => new { game.Number, SeriesId = series.Id, series.StageId })
            .Join(dbContext.ChampionshipStages, item => item.StageId, stage => stage.Id, (item, stage) => new { item.Number, item.SeriesId, Stage = stage.Name, stage.ChampionshipId })
            .Join(championships, item => item.ChampionshipId, championship => championship.Id, (item, championship) => new ChampionshipMatchLink(championship.Name, championship.Slug, item.Stage, item.SeriesId, item.Number))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<ChampionshipTeamFlag?> FlagAsync(int teamId, CancellationToken cancellationToken = default)
    {
        return dbContext.ChampionshipTeams.AsNoTracking()
            .Where(team => team.Id == teamId)
            .Join(dbContext.Championships, team => team.ChampionshipId, championship => championship.Id, (team, championship) => new ChampionshipTeamFlag(team.ChampionshipId, team.Flag, team.PendingFlag, championship.Status, team.CaptainCommunityId, team.ViceCaptainCommunityId))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ChampionshipNextGame?> NextGameAsync(DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        var from = nowUtc.AddHours(-AppConsts.ChampionshipNextGameLiveHours);
        var until = nowUtc.AddDays(AppConsts.ChampionshipMaxNextGameBannerDays);

        var candidates = await dbContext.ChampionshipSeries.AsNoTracking()
            .Where(series => !series.Finished && !series.Bye && series.TeamAId != null && series.TeamBId != null && series.ScheduledAtUtc != null && series.ScheduledAtUtc >= from && series.ScheduledAtUtc <= until)
            .Join(dbContext.ChampionshipStages, series => series.StageId, stage => stage.Id, (series, stage) => new { series.Id, series.ScheduledAtUtc, series.TeamAId, series.TeamBId, stage.ChampionshipId })
            .Join(dbContext.Championships, item => item.ChampionshipId, championship => championship.Id, (item, championship) => new { item.Id, item.ScheduledAtUtc, item.TeamAId, item.TeamBId, item.ChampionshipId, championship.Slug, championship.Name, championship.Status, championship.NextGameBannerDays, championship.BroadcastMinutesBefore })
            .Where(item => item.Status == ChampionshipStatus.Running && item.NextGameBannerDays > 0)
            .ToListAsync(cancellationToken);

        var next = candidates
            .Where(item => item.ScheduledAtUtc!.Value <= nowUtc.AddDays(item.NextGameBannerDays))
            .OrderBy(item => item.ScheduledAtUtc)
            .ThenBy(item => item.Id)
            .FirstOrDefault();

        if (next == null)
            return null;

        var teams = await dbContext.ChampionshipTeams.AsNoTracking().Where(team => team.Id == next.TeamAId || team.Id == next.TeamBId).ToDictionaryAsync(team => team.Id, cancellationToken);

        if (!teams.TryGetValue(next.TeamAId!.Value, out var teamA) || !teams.TryGetValue(next.TeamBId!.Value, out var teamB))
            return null;

        var broadcasts = await dbContext.ChampionshipBroadcasts.AsNoTracking()
            .Where(broadcast => broadcast.ChampionshipId == next.ChampionshipId)
            .OrderBy(broadcast => broadcast.Order).ThenBy(broadcast => broadcast.Id)
            .Select(broadcast => new ChampionshipBroadcastLink(broadcast.Title, broadcast.Url))
            .ToListAsync(cancellationToken);
        var inProgress = await dbContext.ChampionshipGames.AsNoTracking().AnyAsync(game => game.SeriesId == next.Id && game.Status == ChampionshipGameStatus.InProgress, cancellationToken);

        return new ChampionshipNextGame(next.ChampionshipId, next.Slug, next.Name, next.Id, next.ScheduledAtUtc!.Value, teamA.Id, teamA.Name, teamA.Flag, teamB.Id, teamB.Name, teamB.Flag)
        {
            Broadcasts = broadcasts,
            BroadcastMinutesBefore = next.BroadcastMinutesBefore,
            InProgress = inProgress
        };
    }
}
