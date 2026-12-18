using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

public sealed record BearerSecurityScheme : SecurityScheme
{
    public override string Scheme { get; init; } = "bearer";

    [JsonPropertyName("authorization")]
    public Uri? Authorization { get; init; }

    [JsonPropertyName("alg")]
    public string? Alg { get; init; }

    [JsonPropertyName("format")]
    public string? Format { get; init; }

    [JsonPropertyName("in")]
    public string? In { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
