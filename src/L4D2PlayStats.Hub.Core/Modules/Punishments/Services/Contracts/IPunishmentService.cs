using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Abandons.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Models;

namespace L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;

public interface IPunishmentService
{
    Task<Dictionary<long, int>> TotalsAsync(DateTime? fromUtc, DateTime? toUtc, CancellationToken cancellationToken = default);
    Task<List<ChargedAbandon>> ChargedAbandonsAsync(CancellationToken cancellationToken = default);
    Task<Page<Punishment>> PageAsync(PunishmentListQuery query, int page, int size, CancellationToken cancellationToken = default);
    Task<int> PointsAsync(PunishmentListQuery query, CancellationToken cancellationToken = default);
    Task<List<Punishment>> HistoryAsync(long communityId, bool includeHidden, CancellationToken cancellationToken = default);
    Task<PunishmentSaveResult> AddAsync(long communityId, PunishmentDetails details, long? actor, CancellationToken cancellationToken = default);
    Task<PunishmentSaveResult> EditAsync(int id, PunishmentDetails details, long? actor, CancellationToken cancellationToken = default);
    Task<bool> RevokeAsync(int id, string? reason, long? actor, CancellationToken cancellationToken = default);
    Task<bool> HideAsync(int id, string? reason, long? actor, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
