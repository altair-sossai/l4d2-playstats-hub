namespace L4D2PlayStats.Hub.Web.Helpers;

public static class PunishmentReasons
{
    public static bool IsPreset(string? choice)
    {
        return choice != null && AppConsts.PunishmentReasons.Contains(choice);
    }

    public static bool IsValid(string? choice)
    {
        return choice == null || choice == AppConsts.PunishmentReasonOther || IsPreset(choice);
    }
}
