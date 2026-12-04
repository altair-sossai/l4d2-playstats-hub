namespace L4D2PlayStats.Hub.Web.Models.Punishments;

public record PunishmentTableModel(IReadOnlyCollection<PunishmentRow> Rows, TimeZoneInfo TimeZone, bool Administration, bool ShowPlayer);
