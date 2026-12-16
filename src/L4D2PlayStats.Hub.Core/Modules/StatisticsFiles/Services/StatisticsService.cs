using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.GameModes.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Seasons.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Servers;
using L4D2PlayStats.Hub.Core.Modules.Servers.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Exceptions;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Extensions;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Helpers;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Models;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using ParsedStatistics = L4D2PlayStats.Statistics;

namespace L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Services;

public class StatisticsService(
    HubDbContext dbContext,
    HubState hubState,
    ISeasonService seasonService,
    IGameModeService gameModeService,
    IMatchBuildService matchBuildService,
    IGameServerPresence presence,
    IClock clock) : IStatisticsService
{
    public async Task<UploadResult> UploadAsync(GameServer server, string? fileName, string? content, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new StatisticsRejectedException("Invalid file name");

        if (string.IsNullOrEmpty(content) || !ParsedStatistics.TryParse(content, out var statistics) || statistics == null)
            throw new StatisticsRejectedException("Invalid content");

        var fileDate = StatisticsFileDates.ToDate(fileName);

        if (fileDate == null || !statistics.IsComplete)
        {
            if (fileDate == null || fileDate < clock.UtcNow.AddHours(-AppConsts.UploadRetryWindowInHours))
                return new UploadResult(fileName, true);

            throw new StatisticsRejectedException("Incomplete statistics");
        }

        await using (await hubState.LockAsync(cancellationToken))
        {
            var season = await seasonService.GetOrCreateAsync(fileDate.Value, cancellationToken);
            var file = await dbContext.StatisticsFiles.FirstOrDefaultAsync(f => f.GameServerId == server.Id && f.FileName == fileName, cancellationToken);

            if (file == null)
            {
                file = new StatisticsFile { GameServerId = server.Id, FileName = fileName };
                dbContext.StatisticsFiles.Add(file);
            }

            file.FileDate = fileDate.Value;
            file.SeasonId = season.Id;
            file.Content = content;
            file.UploadedAtUtc = clock.UtcNow;
            file.Apply(statistics);

            await gameModeService.RegisterSeenAsync(file.ConfigurationName, file.TeamSize, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            await matchBuildService.RebuildAroundAsync(server.Id, season.Id, file.FileDate, cancellationToken);
        }

        presence.StatisticsReceived(server.Id);

        return new UploadResult(fileName, true);
    }

    public async Task<StatisticsFile?> UpdateScoreAsync(int fileId, int teamAScore, int teamBScore, CancellationToken cancellationToken = default)
    {
        if (teamAScore < 0 || teamAScore > AppConsts.MaxScore || teamBScore < 0 || teamBScore > AppConsts.MaxScore)
            return null;

        await using (await hubState.LockAsync(cancellationToken))
        {
            var file = await dbContext.StatisticsFiles.FirstOrDefaultAsync(f => f.Id == fileId, cancellationToken);
            if (file == null)
                return null;

            if (!ParsedStatistics.TryParse(file.Content, out var statistics) || statistics?.Scoring?.TeamA == null || statistics.Scoring.TeamB == null)
                return null;

            statistics.Scoring.TeamA.Score = teamAScore;
            statistics.Scoring.TeamB.Score = teamBScore;

            file.Content = statistics.ToString();
            file.Apply(statistics);

            await dbContext.SaveChangesAsync(cancellationToken);
            await matchBuildService.RebuildAroundAsync(file.GameServerId, file.SeasonId, file.FileDate, cancellationToken);

            return file;
        }
    }

    // Puts another player on one line of a map: a survivor or an infected of one round half. The file is saved with
    // the change and the matches around the map are rebuilt, so the result and the ranking follow.
    public async Task<PlayerReplacementResult> ReplacePlayerAsync(int fileId, int half, bool survivor, long replaced, long replacement, string? replacementName, CancellationToken cancellationToken = default)
    {
        if (replaced == replacement)
            return PlayerReplacementResult.Failed(PlayerReplacementError.SamePlayer);

        await using (await hubState.LockAsync(cancellationToken))
        {
            var file = await dbContext.StatisticsFiles.FirstOrDefaultAsync(f => f.Id == fileId, cancellationToken);
            if (file == null)
                return PlayerReplacementResult.Failed(PlayerReplacementError.FileNotFound);

            if (!ParsedStatistics.TryParse(file.Content, out var statistics) || statistics == null)
                return PlayerReplacementResult.Failed(PlayerReplacementError.UnreadableFile);

            var name = await ReplacementNameAsync(replacement, replacementName, cancellationToken);

            if (statistics.ReplacePlayer(half, survivor, replaced, replacement, name) is { } error)
                return PlayerReplacementResult.Failed(error.ToReplacementError());

            file.Content = statistics.ToString();
            file.Apply(statistics);

            await dbContext.SaveChangesAsync(cancellationToken);
            await matchBuildService.RebuildAroundAsync(file.GameServerId, file.SeasonId, file.FileDate, cancellationToken);

            return new PlayerReplacementResult(null, file.MatchId);
        }
    }

    // Deletes one map of a match: the other maps are rebuilt into what is left of the match, and the ranking follows.
    public async Task<MatchDeletionResult> DeleteFileAsync(int fileId, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            var file = await dbContext.StatisticsFiles.AsNoTracking().Select(f => new { f.Id, f.MatchId }).FirstOrDefaultAsync(f => f.Id == fileId, cancellationToken);
            if (file == null)
                return MatchDeletionResult.Failed(MatchDeletionError.NotFound);

            if (file.MatchId != null && await InChampionshipAsync(file.MatchId.Value, cancellationToken))
                return MatchDeletionResult.Failed(MatchDeletionError.ChampionshipGame);

            await matchBuildService.DeleteFilesAsync([file.Id], cancellationToken);

            var left = file.MatchId != null && await dbContext.Matches.AnyAsync(m => m.Id == file.MatchId, cancellationToken);

            return new MatchDeletionResult(null, left ? file.MatchId : null);
        }
    }

    // Deletes every map of a match, so it leaves the ranking, the players and the list of matches.
    public async Task<MatchDeletionResult> DeleteMatchAsync(int matchId, CancellationToken cancellationToken = default)
    {
        await using (await hubState.LockAsync(cancellationToken))
        {
            if (!await dbContext.Matches.AnyAsync(m => m.Id == matchId, cancellationToken))
                return MatchDeletionResult.Failed(MatchDeletionError.NotFound);

            if (await InChampionshipAsync(matchId, cancellationToken))
                return MatchDeletionResult.Failed(MatchDeletionError.ChampionshipGame);

            var fileIds = await dbContext.StatisticsFiles.Where(f => f.MatchId == matchId).Select(f => f.Id).ToListAsync(cancellationToken);

            await matchBuildService.DeleteFilesAsync(fileIds, cancellationToken);

            // A match always has its maps; this only covers one that lost them some other way.
            if (await dbContext.Matches.FirstOrDefaultAsync(m => m.Id == matchId, cancellationToken) is { } orphan)
            {
                dbContext.Matches.Remove(orphan);
                await dbContext.SaveChangesAsync(cancellationToken);
                hubState.DataChanged();
            }

            return new MatchDeletionResult(null);
        }
    }

    // The result of a championship game comes from its match: the administration clears it in the championship first.
    private Task<bool> InChampionshipAsync(int matchId, CancellationToken cancellationToken)
    {
        return dbContext.ChampionshipGames.AnyAsync(game => game.MatchId == matchId, cancellationToken);
    }

    // The files keep the in-game name, so the one the player last used on the servers comes first.
    private async Task<string?> ReplacementNameAsync(long replacement, string? replacementName, CancellationToken cancellationToken)
    {
        var profile = await dbContext.PlayerProfiles.AsNoTracking().FirstOrDefaultAsync(p => p.CommunityId == replacement, cancellationToken);

        return PlayerName.Clean(profile?.Name) ?? PlayerName.Clean(profile?.SteamName) ?? replacementName;
    }

    public Task<StatisticsFile?> FindAsync(int fileId, CancellationToken cancellationToken = default)
    {
        return dbContext.StatisticsFiles.AsNoTracking().FirstOrDefaultAsync(f => f.Id == fileId, cancellationToken);
    }
}
