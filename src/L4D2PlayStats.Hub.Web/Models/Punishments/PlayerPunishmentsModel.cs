using L4D2PlayStats.Hub.Core.Modules.Punishments.Extensions;

namespace L4D2PlayStats.Hub.Web.Models.Punishments;

public record PlayerPunishmentsModel(IReadOnlyList<PunishmentRow> Rows)
{
    public static readonly PlayerPunishmentsModel None = new([]);

    public int Total => Rows.Where(row => row.Punishment.Counts()).Sum(row => row.Punishment.Points);
}
