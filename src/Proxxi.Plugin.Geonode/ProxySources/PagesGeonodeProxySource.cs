using System.ComponentModel;
using System.Text.Json;

using Proxxi.Plugin.Sdk.Attributes;
using Proxxi.Plugin.Sdk.Exceptions;
using Proxxi.Plugin.Sdk.Models;
using Proxxi.Plugin.Sdk.ProxySources;

namespace Proxxi.Plugin.Geonode.ProxySources;

[ProxySource("imus663.pagesgeonode", "Pages Geonode")]
[Description("This proxy source featch proxies from county pages of geonode API (https://geonode.com/).")]
[ParameterProxySource("limit", "Count of proxies per page (default: 200, max: 500).")]
[ParameterProxySource("count", "Count of pages (default: 100, max: 1000).")]
public sealed class PagesGeonodeProxySource : IBatchProxySource
{
    private const string UrlForm = "https://proxylist.geonode.com/api/proxy-list?limit={0}&page={1}";

    private readonly HttpClient _httpClient;

    private int _limit = 200;
    private int _count = 100;

    public PagesGeonodeProxySource() : this(new HttpClient()) { }

    internal PagesGeonodeProxySource(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public ValueTask DisposeAsync()
    {
        _httpClient.Dispose();

        return ValueTask.CompletedTask;
    }

    public Task InitializeAsync(IReadOnlyDictionary<string, string> parameters, CancellationToken ct = default)
    {
        if (parameters.TryGetValue("limit", out var limitStr) && int.TryParse(limitStr, out var limit))
            _limit = limit;

        if (_limit > 600 || _limit < 1)
            throw new ProxySourceParameterException("limit", "Limit must be between 1 and 600.");

        if (parameters.TryGetValue("count", out var countStr) && int.TryParse(countStr, out var count))
            _count = count;

        if (_count > 1000 || _count < 1)
            throw new ProxySourceParameterException("count", "Count must be between 1 and 1000.");

        return Task.CompletedTask;
    }

    async Task<IEnumerable<Proxy>> IBatchProxySource.FetchAsync(CancellationToken ct)
    {
        var result = new List<Proxy>();

        var first = true;

        var page = 1;

        while (page <= _count)
        {
            ct.ThrowIfCancellationRequested();

            var url = string.Format(UrlForm, _limit, page);

            await using var stream = await _httpClient.GetStreamAsync(url, ct);

            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            var root = doc.RootElement;

            var data = root.GetProperty("data");

            if (first)
            {
                first = false;

                var total = root.GetProperty("total").GetInt32();
                var totalPages = (int)Math.Ceiling(total / (double)_limit);

                if (totalPages < _count)
                    _count = totalPages;
            }

            ProxyParser.ParseProxies(data, ref result);

            await Task.Delay(100, ct);

            page++;
        }

        return result;
    }
}