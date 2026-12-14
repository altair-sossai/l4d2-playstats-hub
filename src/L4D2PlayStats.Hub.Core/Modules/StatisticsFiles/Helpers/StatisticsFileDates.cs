using L4D2PlayStats.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.StatisticsFiles.Helpers;

public static class StatisticsFileDates
{
    public static DateTime? ToDate(string? fileName)
    {
        return StatisticsFileName.TryParse(fileName, out var name) ? name!.When.AddMilliseconds(name.Round) : null;
    }
}
