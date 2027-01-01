namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const string AbandonsAdminPath = "/admin/abandons";
    public const string RulesPath = "/rules";
    public const int DefaultAbandonMinutesToReturn = 5;
    public const int DefaultAbandonMinutesToReturnAfterConnectionLoss = 10;
    public const int DefaultAbandonEndMatchPercentage = 60;
    public const int AbandonLongestReturnInMinutes = 60;
    public const int AbandonSmallestEndMatchPercentage = 51;
    public const int AbandonRepeatedWindowInMinutes = 2;
    public const int RulesTextMaxLength = 20000;
    public const string PortugueseLanguage = "pt";
    public const string SpanishLanguage = "es";
}
