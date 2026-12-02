namespace L4D2PlayStats.Hub.Core.Infrastructure.Helpers;

public static class ResultTexts
{
    public static string? OrNull(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
