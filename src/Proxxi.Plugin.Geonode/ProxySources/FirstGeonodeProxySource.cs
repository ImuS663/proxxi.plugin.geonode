using System.ComponentModel;
using System.Text.Json;

using Proxxi.Plugin.Sdk.Attributes;
using Proxxi.Plugin.Sdk.Exceptions;
using Proxxi.Plugin.Sdk.Models;
using Proxxi.Plugin.Sdk.ProxySources;

namespace Proxxi.Plugin.Geonode.ProxySources;

[ProxySource("imus663.firstgeonode", "First Page Geonode")]
[Description("This proxy source featch proxies from first page of geonode API (https://geonode.com/).")]
[ParameterProxySource("limit", "Count of proxies per page (default: 200, max: 500).")]
public sealed class FirstGeonodeProxySource : IBatchProxySource
{
    private const string UrlForm = "https://proxylist.geonode.com/api/proxy-list?limit={0}&page={1}";

    private readonly HttpClient _httpClient;

    private int _limit = 200;

    public FirstGeonodeProxySource() : this(new HttpClient()) { }

    internal FirstGeonodeProxySource(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public ValueTask DisposeAsync()
    {
        return ValueTask.CompletedTask;
    }

    public Task InitializeAsync(IReadOnlyDictionary<string, string> parameters, CancellationToken ct = default)
    {
        if (parameters.TryGetValue("limit", out var limitStr) && int.TryParse(limitStr, out var limit))
            _limit = limit;

        if (_limit > 600 || _limit < 1)
            throw new ProxySourceParameterException("limit", "Limit must be between 1 and 600.");

        return Task.CompletedTask;
    }

    public async Task<IEnumerable<Proxy>> FetchAsync(CancellationToken ct)
    {
        var result = new List<Proxy>();

        var url = string.Format(UrlForm, _limit, 1);

        await using var stream = await _httpClient.GetStreamAsync(url, ct);

        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        var data = doc.RootElement.GetProperty("data");

        ProxyParser.ParseProxies(data, ref result);

        return result;
    }
}