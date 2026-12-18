using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

public sealed record ArraySchema : DataSchema
{
    [JsonPropertyName("type")]
    public override required string SchemaType { get; init; } = "array";

    [JsonPropertyName("items")]
    public DataSchema? Items { get; init; }

    [JsonPropertyName("minItems")]
    public int? MinItems { get; init; }

    [JsonPropertyName("maxItems")]
    public int? MaxItems { get; init; }
}
