namespace L4D2PlayStats.Hub.Core.Modules.Skins.Helpers;

public static class SkinLists
{
    public static IEnumerable<Skin> Available(IEnumerable<Skin> skins)
    {
        return skins.Where(skin => skin.Available);
    }
}
