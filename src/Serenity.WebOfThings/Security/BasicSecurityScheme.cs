using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Security;

public sealed record BasicSecurityScheme : SecurityScheme
{
    public override string Scheme { get; init; } = "basic";

    [JsonPropertyName("in")]
    public string? In { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
