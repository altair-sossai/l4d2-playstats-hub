using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Punishments.Extensions;

public static class PunishmentExtensions
{
    public static bool Counts(this Punishment punishment)
    {
        return punishment.Status == PunishmentStatus.Active;
    }

    public static bool IsPublic(this Punishment punishment)
    {
        return punishment.Status != PunishmentStatus.Hidden;
    }
}
