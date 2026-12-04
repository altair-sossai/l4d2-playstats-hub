namespace L4D2PlayStats.Hub.Core.Modules.Administrators.Helpers;

public static class AdminFlags
{
    public static string? Normalize(IEnumerable<char>? flags)
    {
        var letters = (flags ?? []).Select(char.ToLowerInvariant).Where(AppConsts.AdministratorFlagLetters.Contains).ToHashSet();

        if (letters.Count == 0)
            return null;

        if (letters.Contains(AppConsts.AdministratorRootFlag))
            return AppConsts.AdministratorRootFlag.ToString();

        return string.Concat(AppConsts.AdministratorFlagLetters.Where(letters.Contains));
    }

    public static bool IsValid(string? flags)
    {
        return !string.IsNullOrEmpty(flags) && flags.All(AppConsts.AdministratorFlagLetters.Contains);
    }

    public static bool IsValidImmunity(int immunity)
    {
        return immunity is >= 0 and <= AppConsts.AdministratorImmunityMax;
    }
}
