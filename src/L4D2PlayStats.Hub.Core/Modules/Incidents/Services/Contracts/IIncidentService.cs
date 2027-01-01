using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Incidents.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Core.Modules.Incidents.Services.Contracts;

public interface IIncidentService
{
    Task<Page<Incident>> TeamDamagePageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<Incident>> DeathsPageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default);
    Task<Incident?> FindAsync(int incidentId, CancellationToken cancellationToken = default);
    Task<IncidentReportResult> ReportAsync(GameServer server, IncidentReport report, CancellationToken cancellationToken = default);
    Task<bool> PunishAsync(int incidentId, string reason, BanActor actor, CancellationToken cancellationToken = default);
    Task<bool> RevokeAsync(int incidentId, string? reason, BanActor actor, CancellationToken cancellationToken = default);
}
