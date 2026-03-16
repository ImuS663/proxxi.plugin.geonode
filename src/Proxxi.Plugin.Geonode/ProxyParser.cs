using System.Text.Json;

using Proxxi.Plugin.Geonode.Models;
using Proxxi.Plugin.Sdk.Models;

namespace Proxxi.Plugin.Geonode;

internal static class ProxyParser
{
    internal static void ParseProxies(JsonElement data, ref List<Proxy> result)
    {
        foreach (var element in data.EnumerateArray())
        {
            var proxy = element.Deserialize<GeonodeProxy>();

            if (proxy is null)
                continue;

            if (!int.TryParse(proxy.Port, out int port))
                continue;

            var protocols = GetProtocols(proxy);

            result.Add(new Proxy(proxy.Ip, port, null, null, protocols));
        }
    }

    private static Protocols GetProtocols(GeonodeProxy proxy)
    {
        var protocols = Protocols.None;

        if (proxy.Protocols.Contains("http"))
            protocols |= Protocols.Http;

        if (proxy.Protocols.Contains("https"))
            protocols |= Protocols.Https;

        if (proxy.Protocols.Contains("socks4"))
            protocols |= Protocols.Socks4;

        if (proxy.Protocols.Contains("socks5"))
            protocols |= Protocols.Socks5;

        return protocols;
    }
}