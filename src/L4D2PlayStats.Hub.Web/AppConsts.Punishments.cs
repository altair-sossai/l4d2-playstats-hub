namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string PunishmentsAdminUrl = "/admin/punishments";
    public const int PunishmentsPageSize = 20;
    public const string PunishmentsActiveTab = "active";
    public const string PunishmentsRemovedTab = "removed";
    public const string PunishmentsRemovedPageQuery = "removedPage";
    public const string PunishmentsAddQuery = "add";
    public const string PunishmentsTabAnchor = "punishments";
    public const string PunishmentsMatchesUrl = PunishmentsAdminUrl + "/matches";
    public const int PunishmentsMatchesPageSize = 10;
    public const string PunishmentReasonOther = "other";
    public static readonly string[] PunishmentReasons = ["Rage quit (RQ): left the match", "Toxic behaviour"];
    public const string PunishmentSavedTempData = "PunishmentSaved";
    public const string PunishmentRemovedTempData = "PunishmentRemoved";
    public const string PunishmentReasonRequiredMessage = "Choose a reason, or choose Other and write why the player is punished.";
    public const string PunishmentDateInvalidMessage = "Choose the punishment date: a date that is not in the future.";
    public const string PunishmentMatchInvalidMessage = "There is no match with this number.";
    public const string PunishmentNotFoundMessage = "This punishment no longer exists or was already removed.";
}
