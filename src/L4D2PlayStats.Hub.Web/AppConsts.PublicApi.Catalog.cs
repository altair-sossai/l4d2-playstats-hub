namespace L4D2PlayStats.Hub.Web;

public static partial class AppConsts
{
    public const string PublicApiSkinsTag = "Skins";
    public const string PublicApiCampaignsTag = "Campaigns";
    public const string PublicApiCommandsTag = "Commands";
    public const string PublicApiCultureParameter = "culture";
    public const string PublicApiEnglish = "en";
    public const string PublicApiPortuguese = PortugueseCulture;
    public const string PublicApiSpanish = "es";
    public const string PublicApiCultureMessage = "culture must be en, pt-BR or es.";
    public static readonly Dictionary<string, string> PublicApiCultures = new(StringComparer.OrdinalIgnoreCase) { [PublicApiEnglish] = EnglishCulture, [PublicApiPortuguese] = PortugueseCulture, [PublicApiSpanish] = SpanishCulture };
}
