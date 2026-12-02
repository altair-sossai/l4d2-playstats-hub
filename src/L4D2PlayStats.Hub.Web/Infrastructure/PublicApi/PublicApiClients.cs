using System.Net;
using System.Net.Sockets;

namespace L4D2PlayStats.Hub.Web.Infrastructure.PublicApi;

public static class PublicApiClients
{
    public static string Partition(IPAddress? address)
    {
        if (address == null)
            return AppConsts.PublicApiUnknownClient;

        if (address.IsIPv4MappedToIPv6)
            return address.MapToIPv4().ToString();

        if (address.AddressFamily != AddressFamily.InterNetworkV6)
            return address.ToString();

        var bytes = address.GetAddressBytes();

        Array.Clear(bytes, AppConsts.PublicApiIpv6PrefixBytes, bytes.Length - AppConsts.PublicApiIpv6PrefixBytes);

        return $"{new IPAddress(bytes)}{AppConsts.PublicApiIpv6PrefixSuffix}";
    }
}
