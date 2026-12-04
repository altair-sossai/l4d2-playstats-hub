using L4D2PlayStats.Hub.Core.Modules.Players.Models;
using L4D2PlayStats.Hub.Core.Modules.Punishments.Enums;

namespace L4D2PlayStats.Hub.Core.Modules.Punishments.Models;

public record PunishmentListQuery(PlayerSearch Search, PunishmentListFilter Filter);
