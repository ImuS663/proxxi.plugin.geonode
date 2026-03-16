using System.Text.Json.Serialization;

namespace Proxxi.Plugin.Geonode.Models;

public class GeonodeProxy
{
    [JsonPropertyName("ip")]
    public required string Ip { get; set; }

    [JsonPropertyName("port")]
    public required string Port { get; set; }

    [JsonPropertyName("protocols")]
    public required HashSet<string> Protocols { get; set; }
}