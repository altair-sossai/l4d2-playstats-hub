namespace L4D2PlayStats.Hub.Core.Infrastructure.Helpers;

public static class ResultDates
{
    public static DateTime Utc(DateTime value)
    {
        return DateTime.SpecifyKind(value, DateTimeKind.Utc);
    }

    public static DateTime? Utc(DateTime? value)
    {
        return value == null ? null : Utc(value.Value);
    }

    public static DateOnly? Day(DateTime? value)
    {
        return value == null ? null : DateOnly.FromDateTime(value.Value);
    }
}
