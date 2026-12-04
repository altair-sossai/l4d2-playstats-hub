using L4D2PlayStats.Hub.Core.Modules.Punishments;

namespace L4D2PlayStats.Hub.Web.Models.Punishments;

public record PunishmentRow(Punishment Punishment, string Name, string? CreatedBy, string? UpdatedBy, string? RemovedBy);
