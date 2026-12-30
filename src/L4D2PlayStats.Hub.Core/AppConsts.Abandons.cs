namespace L4D2PlayStats.Hub.Core;

public static partial class AppConsts
{
    public const string AbandonsAdminPath = "/admin/abandons";
    public const string RulesPath = "/rules";
    public const int DefaultAbandonMinutesToReturn = 5;
    public const int DefaultAbandonMinutesToReturnAfterConnectionLoss = 10;
    public const int DefaultAbandonFirstPoints = 150;
    public const int DefaultAbandonSecondPoints = 300;
    public const int DefaultAbandonThirdPoints = 500;
    public const int DefaultAbandonFirstBanInHours = 24;
    public const int DefaultAbandonSecondBanInHours = 48;
    public const int DefaultAbandonThirdBanInHours = 168;
    public const int DefaultAbandonDaysToForget = 30;
    public const int DefaultAbandonEndMatchPercentage = 60;
    public const int AbandonLongestReturnInMinutes = 60;
    public const int AbandonLongestBanInHours = 8760;
    public const int AbandonLongestDaysToForget = 365;
    public const int AbandonSmallestEndMatchPercentage = 51;
    public const int AbandonLastStep = 3;
    public const int AbandonRepeatedWindowInMinutes = 2;
    public const int AbandonLongestReportDelayInSeconds = 86400;
    public const int AbandonRevocationReasonMaxLength = 300;
    public const int RulesTextMaxLength = 20000;
    public const string PortugueseLanguage = "pt";
    public const string SpanishLanguage = "es";
}
