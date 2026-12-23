using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Models;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Live.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services;

public class ChampionshipServerService(
    HubDbContext dbContext,
    IClock clock,
    ISettingsService settingsService,
    ILiveServerStore liveStore,
    IPlayerNameService playerNameService,
    IChampionshipLoadService loader,
    IChampionshipLogService log,
    IChampionshipNotificationService notify) : IChampionshipServerService
{
    public async Task<ChampionshipServerSession?> ActiveAsync(int serverId, CancellationToken cancellationToken = default)
    {
        if (!(await settingsService.GetAsync<ModuleSettings>(cancellationToken)).IsEnabled(HubModule.Championships))
            return null;

        var now = clock.UtcNow;
        var open = (await CandidatesAsync(now, cancellationToken))
            .Where(item => item.InProgress || ChampionshipWindows.IsOpen(item.ScheduledAtUtc!.Value, item.MinutesBefore, item.HoursAfter, now))
            .OrderByDescending(item => item.InProgress)
            .ThenBy(item => item.ScheduledAtUtc == null ? TimeSpan.MaxValue : (item.ScheduledAtUtc.Value - now).Duration())
            .ThenBy(item => item.SeriesId)
            .ToList();

        var reserved = open.FirstOrDefault(item => (item.SeriesServerId ?? item.ChampionshipServerId) == serverId);

        if (reserved != null)
            return await SessionAsync(reserved, serverId, cancellationToken);

        var present = liveStore.For(serverId).PresentPlayers;

        if (present.Count == 0)
            return null;

        foreach (var candidate in open.Where(item => item.SeriesServerId == null && item.ChampionshipServerId == null))
        {
            var members = await MembersAsync(candidate.TeamAId, candidate.TeamBId, cancellationToken);
            var needed = Math.Max(1, (candidate.PlayersPerGame + 1) / 2);

            if (members.TeamA.Count(present.Contains) < needed || members.TeamB.Count(present.Contains) < needed)
                continue;

            if (await DetectAsync(candidate.SeriesId, serverId, cancellationToken))
                return await SessionAsync(candidate, serverId, cancellationToken);
        }

        return null;
    }

    private async Task<List<Candidate>> CandidatesAsync(DateTime now, CancellationToken cancellationToken)
    {
        var from = now.AddHours(-AppConsts.ChampionshipMaxServerHoursAfter);
        var until = now.AddMinutes(AppConsts.ChampionshipMaxServerMinutesBefore);

        return await dbContext.ChampionshipSeries.AsNoTracking()
            .Where(series => !series.Bye && !series.Finished && series.TeamAId != null && series.TeamBId != null)
            .Select(series => new { series.Id, series.StageId, series.ScheduledAtUtc, TeamAId = series.TeamAId!.Value, TeamBId = series.TeamBId!.Value, series.ServerId, InProgress = series.Games.Any(game => game.Status == ChampionshipGameStatus.InProgress) })
            .Where(series => series.InProgress || (series.ScheduledAtUtc != null && series.ScheduledAtUtc >= from && series.ScheduledAtUtc <= until))
            .Join(dbContext.ChampionshipStages, series => series.StageId, stage => stage.Id, (series, stage) => new { series, stage.ChampionshipId })
            .Join(dbContext.Championships, item => item.ChampionshipId, championship => championship.Id, (item, championship) => new { item.series, championship })
            .Where(item => item.championship.Status == ChampionshipStatus.Running)
            .Select(item => new Candidate(
                item.series.Id,
                item.series.ScheduledAtUtc,
                item.series.TeamAId,
                item.series.TeamBId,
                item.series.ServerId,
                item.series.InProgress,
                item.championship.Id,
                item.championship.ServerId,
                item.championship.ServerMinutesBefore,
                item.championship.ServerHoursAfter,
                item.championship.PlayersPerGame))
            .ToListAsync(cancellationToken);
    }

    private async Task<bool> DetectAsync(int seriesId, int serverId, CancellationToken cancellationToken)
    {
        var (championship, stage, series) = await loader.SeriesAsync(seriesId, cancellationToken);

        if (series.ServerId != null || championship.ServerId != null)
            return series.ServerId == serverId;

        var server = await dbContext.GameServers.AsNoTracking().Where(item => item.Id == serverId).Select(item => item.Name).FirstOrDefaultAsync(cancellationToken);

        if (server == null)
            return false;

        var title = ChampionshipSeriesService.Title(championship, stage, series);

        series.ServerId = serverId;
        series.ServerDetected = true;
        log.Add(championship.Id, null, "Detected that {0} is played on the server {1}", title, server);
        notify.ServerDetected(championship, title, server);
        await dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private async Task<ChampionshipServerSession> SessionAsync(Candidate candidate, int serverId, CancellationToken cancellationToken)
    {
        var championship = await dbContext.Championships.AsNoTracking()
            .Where(item => item.Id == candidate.ChampionshipId)
            .Select(item => new { item.Name, item.Slug, item.AntiCheatRequired, item.CloseSiteChat, item.RestrictServerAccess })
            .FirstAsync(cancellationToken);
        var members = await MembersAsync(candidate.TeamAId, candidate.TeamBId, cancellationToken);
        var staff = await dbContext.ChampionshipStaff.AsNoTracking().Where(item => item.ChampionshipId == candidate.ChampionshipId).Select(item => item.CommunityId).ToListAsync(cancellationToken);
        var broadcastAccount = await dbContext.GameServers.AsNoTracking().Where(item => item.Id == serverId).Select(item => item.BroadcastCommunityId).FirstOrDefaultAsync(cancellationToken);
        var exempt = await dbContext.ChampionshipAntiCheatExemptions.AsNoTracking().Where(item => item.ChampionshipId == candidate.ChampionshipId).Select(item => item.CommunityId).ToListAsync(cancellationToken);
        var names = exempt.Count == 0 ? [] : await playerNameService.NamesAsync(exempt, cancellationToken);

        if (broadcastAccount != null && !staff.Contains(broadcastAccount.Value))
            staff.Add(broadcastAccount.Value);

        return new ChampionshipServerSession
        {
            ChampionshipId = candidate.ChampionshipId,
            ChampionshipName = championship.Name,
            ChampionshipSlug = championship.Slug,
            SeriesId = candidate.SeriesId,
            ServerId = serverId,
            FirstMap = await FirstMapAsync(candidate.SeriesId, cancellationToken),
            AntiCheatRequired = championship.AntiCheatRequired,
            CloseSiteChat = championship.CloseSiteChat,
            RestrictAccess = championship.RestrictServerAccess,
            Players = [.. members.TeamA.Concat(members.TeamB).Distinct()],
            Staff = staff,
            AntiCheatExemptions = exempt.ToDictionary(id => id, id => names.GetValueOrDefault(id) ?? id.ToString(System.Globalization.CultureInfo.InvariantCulture))
        };
    }

    private async Task<string?> FirstMapAsync(int seriesId, CancellationToken cancellationToken)
    {
        var games = await dbContext.ChampionshipGames.AsNoTracking()
            .Where(game => game.SeriesId == seriesId)
            .OrderBy(game => game.Number)
            .Select(game => new { game.Status, Map = dbContext.CampaignMaps.Where(map => map.CampaignId == game.CampaignId).OrderBy(map => map.Order).Select(map => map.MapName).FirstOrDefault() })
            .ToListAsync(cancellationToken);

        return games.All(game => game.Status == ChampionshipGameStatus.Pending) ? games.FirstOrDefault()?.Map : null;
    }

    private async Task<(List<long> TeamA, List<long> TeamB)> MembersAsync(int teamAId, int teamBId, CancellationToken cancellationToken)
    {
        var members = await dbContext.ChampionshipTeamMembers.AsNoTracking()
            .Where(member => member.TeamId == teamAId || member.TeamId == teamBId)
            .Select(member => new { member.TeamId, member.CommunityId })
            .ToListAsync(cancellationToken);

        return ([.. members.Where(member => member.TeamId == teamAId).Select(member => member.CommunityId)], [.. members.Where(member => member.TeamId == teamBId).Select(member => member.CommunityId)]);
    }

    private sealed record Candidate(int SeriesId, DateTime? ScheduledAtUtc, int TeamAId, int TeamBId, int? SeriesServerId, bool InProgress, int ChampionshipId, int? ChampionshipServerId, int MinutesBefore, int HoursAfter, int PlayersPerGame);
}
