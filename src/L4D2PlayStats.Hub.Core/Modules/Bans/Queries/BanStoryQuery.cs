using L4D2PlayStats.Hub.Core.Data;
using L4D2PlayStats.Hub.Core.Modules.Abandons;
using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Queries.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Clips;
using L4D2PlayStats.Hub.Core.Modules.Clips.Models;
using L4D2PlayStats.Hub.Core.Modules.Clips.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Incidents;
using L4D2PlayStats.Hub.Core.Modules.Settings.Enums;
using L4D2PlayStats.Hub.Core.Modules.Settings.Models;
using L4D2PlayStats.Hub.Core.Modules.Settings.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace L4D2PlayStats.Hub.Core.Modules.Bans.Queries;

public class BanStoryQuery(HubDbContext dbContext, IClipService clipService, ISettingsService settingsService) : IBanStoryQuery
{
    public async Task<List<BanStory>> FindAsync(IReadOnlyCollection<Ban> bans, CancellationToken cancellationToken = default)
    {
        var modules = await settingsService.GetAsync<ModuleSettings>(cancellationToken);
        var abandons = await AbandonsAsync(bans, cancellationToken);
        var incidents = await IncidentsAsync(bans, cancellationToken);
        var reports = await ReportsAsync(bans, cancellationToken);

        List<GameMoment> moments =
        [
            .. abandons.Values.Select(MomentOf),
            .. incidents.Values.Select(MomentOf)
        ];

        var clips = modules.IsEnabled(HubModule.Clips);
        var cuts = clips ? await clipService.CutsAsync(moments, cancellationToken) : new Dictionary<GameMoment, Clip>();

        return
        [
            .. bans.Select(ban =>
            {
                var abandon = ban.AbandonId is { } abandonId ? abandons.GetValueOrDefault(abandonId) : null;
                var incident = ban.IncidentId is { } incidentId ? incidents.GetValueOrDefault(incidentId) : null;
                var report = ban.ReportId is { } reportId ? reports.GetValueOrDefault(reportId) : null;
                var moment = abandon != null ? MomentOf(abandon) : incident != null ? MomentOf(incident) : null;

                return new BanStory
                {
                    Ban = ban,
                    Abandon = abandon,
                    Incident = incident,
                    Report = report?.PublishedAtUtc != null && modules.IsEnabled(HubModule.BanRequests) ? report : null,
                    Clip = moment != null ? cuts.GetValueOrDefault(moment) : clips ? report?.Clip : null
                };
            })
        ];
    }

    private async Task<Dictionary<int, Abandon>> AbandonsAsync(IReadOnlyCollection<Ban> bans, CancellationToken cancellationToken)
    {
        List<int> ids = [.. bans.Where(ban => ban.AbandonId != null).Select(ban => ban.AbandonId!.Value)];

        if (ids.Count == 0)
            return [];

        return await dbContext.Abandons
            .AsNoTracking()
            .Include(abandon => abandon.GameServer)
            .Where(abandon => ids.Contains(abandon.Id))
            .ToDictionaryAsync(abandon => abandon.Id, cancellationToken);
    }

    private async Task<Dictionary<int, Incident>> IncidentsAsync(IReadOnlyCollection<Ban> bans, CancellationToken cancellationToken)
    {
        List<int> ids = [.. bans.Where(ban => ban.IncidentId != null).Select(ban => ban.IncidentId!.Value)];

        if (ids.Count == 0)
            return [];

        return await dbContext.Incidents
            .AsNoTracking()
            .Include(incident => incident.GameServer)
            .Where(incident => ids.Contains(incident.Id))
            .ToDictionaryAsync(incident => incident.Id, cancellationToken);
    }

    private async Task<Dictionary<int, BanReport>> ReportsAsync(IReadOnlyCollection<Ban> bans, CancellationToken cancellationToken)
    {
        List<int> ids = [.. bans.Where(ban => ban.ReportId != null).Select(ban => ban.ReportId!.Value)];

        if (ids.Count == 0)
            return [];

        return await dbContext.Set<BanReport>()
            .AsNoTracking()
            .Include(report => report.Clip)
            .ThenInclude(clip => clip!.Broadcast)
            .ThenInclude(broadcast => broadcast.Marks)
            .Where(report => ids.Contains(report.Id))
            .ToDictionaryAsync(report => report.Id, cancellationToken);
    }

    private static GameMoment MomentOf(Abandon abandon)
    {
        return new GameMoment(abandon.GameServerId, abandon.LeftAtUtc);
    }

    private static GameMoment MomentOf(Incident incident)
    {
        return new GameMoment(incident.GameServerId, incident.HappenedAtUtc);
    }
}
