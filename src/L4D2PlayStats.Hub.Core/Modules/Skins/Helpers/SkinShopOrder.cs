using System.Globalization;

namespace L4D2PlayStats.Hub.Core.Modules.Skins.Helpers;

public static class SkinShopOrder
{
    public static IEnumerable<Skin> Sort(IEnumerable<Skin> skins)
    {
        return skins
            .OrderByDescending(skin => skin.Rarity)
            .ThenByDescending(skin => skin.Price)
            .ThenBy(skin => SkinWeapons.Order(skin.Weapon))
            .ThenBy(skin => skin.Title(CultureInfo.InvariantCulture));
    }
}
