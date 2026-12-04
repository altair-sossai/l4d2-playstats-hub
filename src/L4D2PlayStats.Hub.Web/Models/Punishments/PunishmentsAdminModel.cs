namespace L4D2PlayStats.Hub.Web.Models.Punishments;

public class PunishmentsAdminModel
{
    public required PagedListModel<PunishmentRow> Active { get; init; }
    public required PagedListModel<PunishmentRow> Removed { get; init; }
    public required int ActivePoints { get; init; }
    public required string Tab { get; init; }
    public required string ReturnUrl { get; init; }
    public required TimeZoneInfo TimeZone { get; init; }
    public required string Now { get; init; }
    public required int DefaultPoints { get; init; }
    public string? Search { get; init; }
}
