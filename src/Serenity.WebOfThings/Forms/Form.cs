using Serenity.WebOfThings.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Forms;

public sealed record Form
{
    [JsonPropertyName("href")]
    public required string Href { get; init; }

    [JsonPropertyName("contentType")]
    public string? ContentType { get; init; }

    [JsonPropertyName("contentCoding")]
    public string? ContentCoding { get; init; }

    [JsonPropertyName("op")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string>? Op { get; init; }

    [JsonPropertyName("subprotocol")]
    public string? Subprotocol { get; init; }

    [JsonPropertyName("security")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string>? Security { get; init; }

    [JsonPropertyName("scopes")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string>? Scopes { get; init; }

    [JsonPropertyName("response")]
    public ExpectedResponse? Response { get; init; }

    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}