using Serenity.WebOfThings.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

[JsonConverter(typeof(SecuritySchemeJsonConverter))]
public abstract record SecurityScheme
{
    [JsonPropertyName("scheme")]
    public abstract string Scheme { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("proxy")]
    public Uri? Proxy { get; init; }

    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
