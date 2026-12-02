namespace L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;

public static class GameServerDescription
{
    public static string? Normalize(string? description)
    {
        return string.IsNullOrWhiteSpace(description) ? null : description.Trim().ReplaceLineEndings(AppConsts.GameServerDescriptionLineBreak);
    }

    public static bool FitsMaxLength(string? description)
    {
        return (Normalize(description)?.Length ?? 0) <= AppConsts.GameServerDescriptionMaxLength;
    }
}
