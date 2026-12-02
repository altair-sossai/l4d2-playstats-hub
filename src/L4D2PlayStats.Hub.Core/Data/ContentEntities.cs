using L4D2PlayStats.Hub.Core.Modules.BanReports;
using L4D2PlayStats.Hub.Core.Modules.Bans;
using L4D2PlayStats.Hub.Core.Modules.Championships;
using L4D2PlayStats.Hub.Core.Modules.Skins;

namespace L4D2PlayStats.Hub.Core.Data;

public static class ContentEntities
{
    private static readonly HashSet<string?> Namespaces = [typeof(Championship).Namespace, typeof(Ban).Namespace, typeof(BanReport).Namespace, typeof(Skin).Namespace];

    public static bool IsContent(Type type)
    {
        return Namespaces.Contains(type.Namespace);
    }
}
