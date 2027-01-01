using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Campaigns.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.GameModes.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Matches.Models;
using L4D2PlayStats.Hub.Core.Modules.Matches.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Matches.Settings;
using L4D2PlayStats.Hub.Core.Modules.Players;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.StatisticsFiles;
using Microsoft.EntityFrameworkCore;
using ParsedStatistics = L4D2PlayStats.Statistics;

namespace L4D2PlayStats.Hub.Core.Modules.Matches.Services;

public class MatchBuildService(
    HubDbContext dbContext,
    HubState hubState,
    ICampaignService campaignService,
    IGameModeService gameModeService,
    ISettingsService settingsService,
    IPlayerRegistryService playerRegistryService,
    IClock clock,
    IChampionshipMatchService championshipMatchService) : IMatchBuildService
{
    private readonly HashSet<long> _touched = [];
    private readonly List<Match> _built = [];

    public async Task RebuildAroundAsync(int gameServerId, int seasonId, DateTime fileDate, CancellationToken cancellationToken = default)
    {
        var dates = await dbContext.StatisticsFiles
            .Where(f => f.GameServerId == gameServerId && f.SeasonId == seasonId)
            .OrderBy(f => f.FileDate)
            .Select(f => f.FileDate)
            .ToListAsync(cancellationToken);

        var ranking = await settingsService.GetAsync<RankingSettings>(cancellationToken);
        var cluster = FileClusters.Around(dates, fileDate, ranking.MatchGap);
        if (cluster == null)
            return;

        var files = await dbContext.StatisticsFiles
            .Where(f => f.GameServerId == gameServerId && f.SeasonId == seasonId && f.FileDate >= cluster.Value.Start && f.FileDate <= cluster.Value.End)
            .ToListAsync(cancellationToken);

        _touched.Clear();
        _built.Clear();

        await RebuildAsync(gameServerId, seasonId, files, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await playerRegistryService.RefreshAsync([.. _touched], cancellationToken);

        hubState.DataChanged();

        await championshipMatchService.SyncAsync(_built.Select(match => match.Id).Where(id => id > 0).ToList(), cancellationToken);
    }

    // Deletes maps and rebuilds every match of the groups they were in: the rest of a match keeps its numbers, a match
    // left without maps goes away, and the ranking, the players and the championships follow.
    public async Task DeleteFilesAsync(IReadOnlyCollection<int> fileIds, CancellationToken cancellationToken = default)
    {
        var deleted = await dbContext.StatisticsFiles.Where(f => fileIds.Contains(f.Id)).ToListAsync(cancellationToken);
        if (deleted.Count == 0)
            return;

        var gap = (await settingsService.GetAsync<RankingSettings>(cancellationToken)).MatchGap;
        var matchIds = deleted.Where(f => f.MatchId != null).Select(f => f.MatchId!.Value).Distinct().ToList();

        _touched.Clear();
        _built.Clear();

        var remaining = new List<(int GameServerId, int SeasonId, List<StatisticsFile> Files)>();

        foreach (var scope in deleted.GroupBy(f => (f.GameServerId, f.SeasonId)))
        {
            var dates = await dbContext.StatisticsFiles
                .Where(f => f.GameServerId == scope.Key.GameServerId && f.SeasonId == scope.Key.SeasonId)
                .OrderBy(f => f.FileDate)
                .Select(f => f.FileDate)
                .ToListAsync(cancellationToken);

            var clusters = scope.Select(file => FileClusters.Around(dates, file.FileDate, gap)!.Value).ToList();
            var (start, end) = (clusters.Min(cluster => cluster.Start), clusters.Max(cluster => cluster.End));

            var files = await dbContext.StatisticsFiles
                .Where(f => f.GameServerId == scope.Key.GameServerId && f.SeasonId == scope.Key.SeasonId && f.FileDate >= start && f.FileDate <= end)
                .OrderBy(f => f.FileDate)
                .ToListAsync(cancellationToken);

            remaining.Add((scope.Key.GameServerId, scope.Key.SeasonId, files.Except(deleted).ToList()));
        }

        var stillUsed = remaining.SelectMany(scope => scope.Files).Where(f => f.MatchId != null).Select(f => f.MatchId!.Value).ToHashSet();
        var emptied = await dbContext.Matches.Include(m => m.Players).Where(m => matchIds.Contains(m.Id)).ToListAsync(cancellationToken);

        foreach (var match in emptied.Where(match => !stillUsed.Contains(match.Id)))
        {
            _touched.UnionWith(match.Players.Select(p => p.CommunityId));
            dbContext.Matches.Remove(match);
        }

        // The maps leave and what is left is rebuilt as one change: a deletion cut in the middle, by an error or by a
        // request that was given up, deletes nothing.
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.StatisticsFiles.RemoveRange(deleted);
        await dbContext.SaveChangesAsync(cancellationToken);

        foreach (var scope in remaining)
        foreach (var cluster in FileClusters.Split(scope.Files, gap))
        {
            // A match split by the gap the deleted maps left belongs to the group rebuilt first; the later groups
            // start their own matches instead of replacing it.
            var claimed = _built.Select(match => match.Id).ToHashSet();

            foreach (var file in cluster.Where(file => file.MatchId != null && claimed.Contains(file.MatchId.Value)))
            {
                file.MatchId = null;
                file.Match = null;
            }

            await RebuildAsync(scope.GameServerId, scope.SeasonId, cluster, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await playerRegistryService.RefreshAsync([.. _touched], cancellationToken);
        await championshipMatchService.SyncAsync(_built.Select(match => match.Id).Where(id => id > 0).ToList(), cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        hubState.DataChanged();
    }

    public async Task<int> RebuildAllAsync(CancellationToken cancellationToken = default)
    {
        var scopes = await dbContext.StatisticsFiles
            .Select(f => new { f.GameServerId, f.SeasonId })
            .Distinct()
            .ToListAsync(cancellationToken);

        var gap = (await settingsService.GetAsync<RankingSettings>(cancellationToken)).MatchGap;
        var matches = 0;

        foreach (var scope in scopes)
        {
            var files = await dbContext.StatisticsFiles
                .Where(f => f.GameServerId == scope.GameServerId && f.SeasonId == scope.SeasonId)
                .OrderBy(f => f.FileDate)
                .ToListAsync(cancellationToken);

            foreach (var cluster in FileClusters.Split(files, gap))
                matches += await RebuildAsync(scope.GameServerId, scope.SeasonId, cluster, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);
            dbContext.ChangeTracker.Clear();
            _touched.Clear();
            _built.Clear();
        }

        await playerRegistryService.BackfillAsync(cancellationToken);
        dbContext.ChangeTracker.Clear();

        hubState.DataChanged();

        return matches;
    }

    public async Task<int> BackfillTankWipesAsync(CancellationToken cancellationToken = default)
    {
        var state = await settingsService.GetAsync<MatchBackfillState>(cancellationToken);
        if (state.TankWipes && state.TankWipeFiles)
            return 0;

        var changed = 0;

        if (!state.TankWipes)
            changed += await BackfillMatchPlayerTankWipesAsync(cancellationToken);

        if (!state.TankWipeFiles)
            changed += await BackfillFileTankWipesAsync(cancellationToken);

        state.TankWipes = true;
        state.TankWipeFiles = true;
        await settingsService.SaveAsync(state, cancellationToken);

        return changed;
    }

    private async Task<int> BackfillMatchPlayerTankWipesAsync(CancellationToken cancellationToken)
    {
        var matchIds = await dbContext.Matches.OrderBy(m => m.Id).Select(m => m.Id).ToListAsync(cancellationToken);
        var players = 0;

        foreach (var chunk in matchIds.Chunk(AppConsts.MatchBackfillBatchSize))
        {
            var ids = chunk.ToList();
            var rows = await dbContext.MatchPlayers.Where(p => ids.Contains(p.MatchId)).ToListAsync(cancellationToken);
            var files = await dbContext.StatisticsFiles
                .Where(f => f.MatchId != null && ids.Contains(f.MatchId.Value))
                .Select(f => new { MatchId = f.MatchId!.Value, f.Content })
                .ToListAsync(cancellationToken);

            var wipes = files
                .GroupBy(f => f.MatchId)
                .ToDictionary(group => group.Key, group => TankWipes.Count(group.Select(f => Parse(f.Content)).OfType<ParsedStatistics>()));

            foreach (var row in rows)
            {
                var value = row.TeamA || row.TeamB ? wipes.GetValueOrDefault(row.MatchId)?.GetValueOrDefault(row.CommunityId) ?? 0 : 0;
                if (row.TankWipes == value)
                    continue;

                row.TankWipes = value;
                players++;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            dbContext.ChangeTracker.Clear();
        }

        return players;
    }

    private async Task<int> BackfillFileTankWipesAsync(CancellationToken cancellationToken)
    {
        var fileIds = await dbContext.StatisticsFiles.OrderBy(f => f.Id).Select(f => f.Id).ToListAsync(cancellationToken);
        var changed = 0;

        foreach (var chunk in fileIds.Chunk(AppConsts.MatchBackfillBatchSize))
        {
            var ids = chunk.ToList();
            var files = await dbContext.StatisticsFiles.Where(f => ids.Contains(f.Id)).ToListAsync(cancellationToken);

            foreach (var file in files)
            {
                var statistics = Parse(file.Content);
                if (statistics == null)
                    continue;

                var (teamA, teamB) = (file.TankWipeByTeamA, file.TankWipeByTeamB);

                file.ApplyTankWipes(statistics);

                if (file.TankWipeByTeamA != teamA || file.TankWipeByTeamB != teamB)
                    changed++;
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            dbContext.ChangeTracker.Clear();
        }

        return changed;
    }

    private async Task<int> RebuildAsync(int gameServerId, int seasonId, List<StatisticsFile> files, CancellationToken cancellationToken)
    {
        var catalog = await campaignService.GetCatalogAsync(cancellationToken);
        var ruleSet = await gameModeService.GetRuleSetAsync(cancellationToken);
        var settings = await settingsService.GetAsync<RankingSettings>(cancellationToken);

        var matchIds = files.Where(f => f.MatchId != null).Select(f => f.MatchId!.Value).Distinct().ToList();
        var replaceable = matchIds.Count == 0
            ? []
            : await dbContext.Matches.Include(m => m.Players).Where(m => matchIds.Contains(m.Id)).ToListAsync(cancellationToken);

        _touched.UnionWith(replaceable.SelectMany(m => m.Players).Select(p => p.CommunityId));

        var assemblyFiles = files.Select(file => new AssemblyFile(file, Parse(file.Content)));
        var drafts = MatchAssembler.Assemble(assemblyFiles, catalog, settings.IncludeUnknownCampaigns);
        var matches = new List<Match>();

        var built = drafts.Select(draft => MatchFactory.Create(draft, gameServerId, seasonId, ruleSet)).ToList();
        var kept = MatchIdentity.Pair(built, replaceable);

        for (var index = 0; index < drafts.Count; index++)
        {
            var draft = drafts[index];
            var match = Store(built[index], kept.GetValueOrDefault(built[index]));
            var order = draft.Files.Count;

            foreach (var draftFile in draft.Files)
            {
                order--;
                draftFile.File.Match = match;
                draftFile.File.MatchId = match.Id == 0 ? null : match.Id;
                draftFile.File.MatchOrder = order;
            }

            matches.Add(match);
            _built.Add(match);
        }

        var used = drafts.SelectMany(draft => draft.Files).Select(draftFile => draftFile.File).ToHashSet();

        foreach (var file in files.Where(file => !used.Contains(file)))
        {
            file.MatchId = null;
            file.Match = null;
            file.MatchOrder = null;
        }

        dbContext.Matches.RemoveRange(replaceable.Except(kept.Values));

        await UpdateProfilesAsync(matches, cancellationToken);

        return matches.Count;
    }

    private Match Store(Match built, Match? kept)
    {
        if (kept == null)
        {
            dbContext.Matches.Add(built);

            return built;
        }

        dbContext.MatchPlayers.RemoveRange(kept.Players);
        kept.Replace(built);

        return kept;
    }

    private async Task UpdateProfilesAsync(List<Match> matches, CancellationToken cancellationToken)
    {
        var seen = new Dictionary<long, (string? Name, DateTime When)>();

        foreach (var match in matches.OrderBy(m => m.LastFileDate))
        foreach (var player in match.Players.Where(p => SteamIds.IsValid(p.CommunityId)))
        {
            var when = match.EndedAtUtc ?? clock.UtcNow;
            var name = string.IsNullOrEmpty(player.Name) && seen.TryGetValue(player.CommunityId, out var previous) ? previous.Name : player.Name;

            seen[player.CommunityId] = (name, when);
        }

        if (seen.Count == 0)
            return;

        _touched.UnionWith(seen.Keys);

        var ids = seen.Keys.ToList();
        var profiles = await dbContext.PlayerProfiles.Where(p => ids.Contains(p.CommunityId)).ToDictionaryAsync(p => p.CommunityId, cancellationToken);

        foreach (var local in dbContext.PlayerProfiles.Local.Where(p => seen.ContainsKey(p.CommunityId)))
            profiles.TryAdd(local.CommunityId, local);

        foreach (var (communityId, (name, when)) in seen)
        {
            if (!profiles.TryGetValue(communityId, out var profile))
            {
                profile = new PlayerProfile { CommunityId = communityId, FirstSeenAtUtc = when, LastSeenAtUtc = when };
                dbContext.PlayerProfiles.Add(profile);
            }

            if (when < profile.FirstSeenAtUtc)
                profile.FirstSeenAtUtc = when;

            if (when < profile.LastSeenAtUtc)
                continue;

            profile.LastSeenAtUtc = when;

            if (!string.IsNullOrEmpty(name))
                profile.Name = name;
        }
    }

    private static ParsedStatistics? Parse(string content)
    {
        return ParsedStatistics.TryParse(content, out var statistics) ? statistics : null;
    }
}
