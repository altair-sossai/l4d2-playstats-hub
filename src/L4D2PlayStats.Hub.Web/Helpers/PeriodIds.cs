namespace L4D2PlayStats.Hub.Web.Helpers;

public static class PeriodIds
{
    public static bool IsAllTime(string? period)
    {
        return period == AppConsts.AllTimeHistoryId;
    }
}
