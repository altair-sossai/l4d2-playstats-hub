namespace L4D2PlayStats.Hub.Core.Infrastructure.Helpers;

public static class ResultNumbers
{
    public static decimal Rate(decimal value)
    {
        return Math.Round(value, AppConsts.ResultRateDecimals, MidpointRounding.AwayFromZero);
    }
}
