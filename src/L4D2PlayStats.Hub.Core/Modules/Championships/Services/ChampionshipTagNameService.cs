using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Infrastructure.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Championships.Enums;
using L4D2PlayStats.Hub.Core.Modules.Championships.Helpers;
using L4D2PlayStats.Hub.Core.Modules.Championships.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Championships.Services;

public class ChampionshipTagNameService(HubDbContext dbContext, IClock clock, ISettingsService settingsService) : IChampionshipTagNameService
{
    public async Task<IReadOnlyDictionary<long, string>> ApplyAsync(IReadOnlyDictionary<long, string> forcedNames, CancellationToken cancellationToken = default)
    {
        if (forcedNames.Count == 0 || !await EnabledAsync(cancellationToken))
            return forcedNames;

        var tags = await TagsAsync(clock.UtcNow, cancellationToken);

        if (tags.Count == 0)
            return forcedNames;

        var names = new Dictionary<long, string>(forcedNames);

        foreach (var (communityId, tag) in tags)
            if (names.TryGetValue(communityId, out var name))
                names[communityId] = ChampionshipTagNames.Compose(tag, name);

        return names;
    }

    private async Task<Dictionary<long, string>> TagsAsync(DateTime nowUtc, CancellationToken cancellationToken)
    {
        var from = nowUtc.AddHours(-AppConsts.ChampionshipMaxTeamTagHoursAfter);
        var until = nowUtc.AddMinutes(AppConsts.ChampionshipMaxTeamTagMinutesBefore);

        var candidates = await dbContext.ChampionshipSeries.AsNoTracking()
            .Where(series => !series.Bye && series.TeamAId != null && series.TeamBId != null)
            .Select(series => new { series.Id, series.StageId, series.ScheduledAtUtc, TeamAId = series.TeamAId!.Value, TeamBId = series.TeamBId!.Value, InProgress = series.Games.Any(game => game.Status == ChampionshipGameStatus.InProgress) })
            .Where(series => series.InProgress || (series.ScheduledAtUtc != null && series.ScheduledAtUtc >= from && series.ScheduledAtUtc <= until))
            .Join(dbContext.ChampionshipStages, series => series.StageId, stage => stage.Id, (series, stage) => new { series.Id, series.ScheduledAtUtc, series.TeamAId, series.TeamBId, series.InProgress, stage.ChampionshipId })
            .Join(dbContext.Championships, series => series.ChampionshipId, championship => championship.Id, (series, championship) => new { series.Id, series.ScheduledAtUtc, series.TeamAId, series.TeamBId, series.InProgress, championship.Status, championship.TeamTagNames, championship.TeamTagMinutesBefore, championship.TeamTagHoursAfter })
            .Where(series => series.Status == ChampionshipStatus.Running && series.TeamTagNames)
            .ToListAsync(cancellationToken);

        var active = candidates
            .Where(series => series.InProgress || ChampionshipTagNames.IsActive(series.ScheduledAtUtc!.Value, series.TeamTagMinutesBefore, series.TeamTagHoursAfter, nowUtc))
            .OrderByDescending(series => series.InProgress)
            .ThenBy(series => series.ScheduledAtUtc == null ? TimeSpan.MaxValue : (series.ScheduledAtUtc.Value - nowUtc).Duration())
            .ThenBy(series => series.Id)
            .ToList();

        var tags = new Dictionary<long, string>();

        if (active.Count == 0)
            return tags;

        var teamIds = active.SelectMany(series => new[] { series.TeamAId, series.TeamBId }).Distinct().ToList();

        var teams = await dbContext.ChampionshipTeams.AsNoTracking()
            .Where(team => teamIds.Contains(team.Id) && team.Tag != null)
            .Select(team => new { team.Id, Tag = team.Tag!, Members = team.Members.Select(member => member.CommunityId).ToList() })
            .ToDictionaryAsync(team => team.Id, cancellationToken);

        foreach (var series in active)
            foreach (var teamId in new[] { series.TeamAId, series.TeamBId })
                if (teams.TryGetValue(teamId, out var team))
                    foreach (var communityId in team.Members)
                        tags.TryAdd(communityId, team.Tag);

        return tags;
    }

    private async Task<bool> EnabledAsync(CancellationToken cancellationToken)
    {
        return (await settingsService.GetAsync<ModuleSettings>(cancellationToken)).IsEnabled(HubModule.Championships);
    }
}
