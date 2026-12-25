using System.Globalization;

namespace L4D2PlayStats.Hub.Core.Modules.Servers.Helpers;

public static class GameServerAddress
{
    public static bool IsValid(string? address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return true;

        var trimmed = address.Trim();

        if (trimmed.Length > AppConsts.GameServerAddressMaxLength)
            return false;

        var segments = trimmed.Split(AppConsts.GameServerAddressPortSeparator);
        var host = Uri.CheckHostName(segments[0]);

        if (host != UriHostNameType.Dns && host != UriHostNameType.IPv4)
            return false;

        if (segments.Length == 1)
            return true;

        return segments.Length == 2 && ushort.TryParse(segments[1], NumberStyles.None, CultureInfo.InvariantCulture, out var port) && port > 0;
    }
}
