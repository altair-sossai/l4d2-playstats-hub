namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const int NotificationTextMaxLength = 300;
    public const int NotificationValuesMaxLength = 1000;
    public const int NotificationUrlMaxLength = 300;
    public const char NotificationValueSeparator = '\u001f';
    public const int NotificationRetentionInDays = 90;
    public const string AdministrationPath = "/admin";
    public const string PlayerPathPrefix = "/player/";
    public const string NameRequestsPath = "/name-requests";
    public const string NameRequestsAdminPath = "/admin/forced-names?tab=requests";
    public const string CommunityPath = "/community";
    public const string SkinsPath = "/skins";
    public const string ChatPath = "/servers";
}
