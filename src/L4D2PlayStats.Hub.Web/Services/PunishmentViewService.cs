using L4D2PlayStats.Hub.Core.Infrastructure.Models;
using L4D2PlayStats.Hub.Core.Modules.Players.Services.Contracts;
using L4D2PlayStats.Hub.Core.Modules.Punishments;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Services.Contracts;
using L4D2PlayStats.Hub.Web.Models;
using L4D2PlayStats.Hub.Web.Models.Punishments;
using L4D2PlayStats.Hub.Web.Services.Contracts;

namespace L4D2PlayStats.Hub.Web.Services;

public class PunishmentViewService(IPunishmentService punishmentService, IPlayerNameService playerNameService) : IPunishmentViewService
{
    public async Task<PagedListModel<PunishmentRow>> PageAsync(Page<Punishment> punishments, CancellationToken cancellationToken = default)
    {
        var names = await NamesAsync(punishments.Items, cancellationToken);

        return new PagedListModel<PunishmentRow>(punishments.Map(punishment => Row(punishment, names)));
    }

    public async Task<PlayerPunishmentsModel> PlayerAsync(long communityId, bool administrator, CancellationToken cancellationToken = default)
    {
        var history = await punishmentService.HistoryAsync(communityId, administrator, cancellationToken);

        if (history.Count == 0)
            return PlayerPunishmentsModel.None;

        var names = await NamesAsync(history, cancellationToken);

        return new PlayerPunishmentsModel([.. history.Select(punishment => Row(punishment, names))]);
    }

    private Task<Dictionary<long, string>> NamesAsync(IReadOnlyCollection<Punishment> punishments, CancellationToken cancellationToken)
    {
        List<long> ids = [.. punishments.SelectMany(punishment => new[] { punishment.CommunityId, punishment.CreatedByCommunityId, punishment.UpdatedByCommunityId, punishment.RemovedByCommunityId }).OfType<long>().Distinct()];

        return ids.Count == 0 ? Task.FromResult(new Dictionary<long, string>()) : playerNameService.NamesWithAdministratorsAsync(ids, cancellationToken);
    }

    private static PunishmentRow Row(Punishment punishment, Dictionary<long, string> names)
    {
        return new PunishmentRow(
            punishment,
            names[punishment.CommunityId],
            Actor(names, punishment.CreatedByCommunityId),
            Actor(names, punishment.UpdatedByCommunityId),
            Actor(names, punishment.RemovedByCommunityId));
    }

    private static string? Actor(Dictionary<long, string> names, long? communityId)
    {
        return communityId == null ? null : names[communityId.Value];
    }
}
