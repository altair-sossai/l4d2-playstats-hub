using System.Globalization;
using L4D2PlayStats.Hub.Core.Modules.Players.Helpers;

namespace L4D2PlayStats.Hub.Core.Modules.Skins.Helpers;

public static class SkinLinks
{
    public static string? Shots(string? assetsUrl, Skin skin)
    {
        return skin.HasShots ? SkinAssets.ShotsFolder(assetsUrl, skin.Id) : null;
    }

    public static string Shot(string shots, int number, int version)
    {
        return $"{shots}{number.ToString(CultureInfo.InvariantCulture)}{AppConsts.SkinShotExtension}{AppConsts.SkinShotVersionQuery}{version.ToString(CultureInfo.InvariantCulture)}";
    }

    public static string? Workshop(Skin skin)
    {
        return string.IsNullOrEmpty(skin.WorkshopId) ? null : $"{AppConsts.SkinWorkshopUrl}{Uri.EscapeDataString(skin.WorkshopId)}";
    }

    public static string? Author(Skin skin)
    {
        return skin.AuthorCommunityId == null ? null : SteamIds.ProfileUrl(skin.AuthorCommunityId.Value);
    }
}
