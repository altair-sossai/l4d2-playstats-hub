using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Punishments;

namespace L4D2PlayStats.Hub.Web.Services.Contracts;

public interface IPunishmentViewService
{
    Task<PagedListModel<PunishmentRow>> PageAsync(Page<Punishment> punishments, CancellationToken cancellationToken = default);
    Task<PlayerPunishmentsModel> PlayerAsync(long communityId, bool administrator, CancellationToken cancellationToken = default);
}
