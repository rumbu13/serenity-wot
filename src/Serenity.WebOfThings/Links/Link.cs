using Serenity.WebOfThings.Serialization;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Links;

public sealed record Link
{
    [JsonPropertyName("href")]
    public required string Href { get; init; }

    [JsonPropertyName("rel")]
    public string? Rel { get; init; }

    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("sizes")]
    public string? Sizes { get; init; }

    [JsonPropertyName("hreflang")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string>? HrefLang { get; init; }
}
