using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Bans.Models;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Enums;
using L4D2PlayStats.Hub.Core.Modules.BanReports.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Models;

namespace L4D2PlayStats.Hub.Core.Modules.BanReports.Services.Contracts;

public interface IBanReportService
{
    Task<BanReport?> FindAsync(int reportId, CancellationToken cancellationToken = default);
    Task<Page<BanReport>> PublicPageAsync(BanReportListFilter filter, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<BanReport>> OfPlayerAsync(long requesterId, int page, int size, CancellationToken cancellationToken = default);
    Task<Page<BanReport>> PageAsync(PlayerSearch search, int page, int size, CancellationToken cancellationToken = default);
    Task<int> WaitingAsync(CancellationToken cancellationToken = default);
    Task<string?> ObstacleAsync(long requesterId, long? accusedId, CancellationToken cancellationToken = default);
    Task<BanReport> AskAsync(long requesterId, string? requesterName, long? accusedId, string? reason, int? clipId, CancellationToken cancellationToken = default);
    Task CancelAsync(int reportId, long requesterId, CancellationToken cancellationToken = default);
    Task OpenVoteAsync(int reportId, BanProposal proposal, int hours, BanActor actor, CancellationToken cancellationToken = default);
    Task CloseVoteAsync(int reportId, BanActor actor, CancellationToken cancellationToken = default);
    Task ReopenVoteAsync(int reportId, BanActor actor, CancellationToken cancellationToken = default);
    Task<int> ApplyRulesAsync(BanActor actor, CancellationToken cancellationToken = default);
    Task BanAsync(int reportId, BanProposal proposal, string? note, BanActor actor, CancellationToken cancellationToken = default);
    Task RefuseAsync(int reportId, string? reason, BanActor actor, CancellationToken cancellationToken = default);
    Task<int> RefusePendingOfAsync(long requesterId, string reason, BanActor actor, CancellationToken cancellationToken = default);
    Task<int> RefreshAsync(CancellationToken cancellationToken = default);
}
