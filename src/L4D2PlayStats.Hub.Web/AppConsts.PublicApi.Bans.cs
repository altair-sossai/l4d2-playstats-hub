namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string PublicApiBansTag = "Bans";
    public const string PublicApiBanRequestsTag = "Ban requests";
    public const string PublicApiSearchParameter = "q";
    public const int PublicApiSearchMaxLength = 100;
    public const string PublicApiSearchMessage = "q must have at most 100 characters.";
    public const string PublicApiBanRequestNotFoundMessage = "The ban request does not exist or is not public.";
}
