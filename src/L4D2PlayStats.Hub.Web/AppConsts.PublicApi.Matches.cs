namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string PublicApiMatchesTag = "Matches";
    public const string PublicApiServerParameter = "server";
    public const int PublicApiMinimumYear = 1;
    public const int PublicApiMaximumYear = 9998;
    public const int PublicApiServerMaxLength = Core.AppConsts.GameServerPublicIdMaxLength;
    public const string PublicApiMatchPeriodConflictMessage = "Use only one of season and year.";
    public const string PublicApiMatchYearMessage = "year must be a calendar year, such as 2026.";
    public const string PublicApiServerMessage = "server must have at most 40 characters.";
    public const string PublicApiMatchNotFoundMessage = "The match does not exist.";
    public const string PublicApiMatchMapNotFoundMessage = "The match does not exist or the statistics file is not one of its maps.";
}
