using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

public sealed record StringSchema : DataSchema
{
    [JsonPropertyName("type")]
    public override required string SchemaType { get; init; } = "string";

    [JsonPropertyName("minLength")]
    public int? MinLength { get; init; }

    [JsonPropertyName("maxLength")]
    public int? MaxLength { get; init; }

    [JsonPropertyName("pattern")]
    public string? Pattern { get; init; }

    [JsonPropertyName("format")]
    public string? Format { get; init; }
}
