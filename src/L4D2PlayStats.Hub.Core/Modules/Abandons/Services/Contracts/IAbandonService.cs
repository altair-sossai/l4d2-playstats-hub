using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Servers;

namespace L4D2PlayStats.Hub.Core.Modules.Abandons.Services.Contracts;

public interface IAbandonService
{
    Task<Page<Abandon>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default);
    Task<AbandonReportResult> ReportAsync(GameServer server, AbandonReport report, CancellationToken cancellationToken = default);
    Task<bool> RevokeAsync(int abandonId, string? reason, BanActor actor, CancellationToken cancellationToken = default);
}
