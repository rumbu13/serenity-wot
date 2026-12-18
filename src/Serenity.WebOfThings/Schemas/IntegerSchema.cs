using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

public sealed record IntegerSchema : DataSchema
{
    [JsonPropertyName("type")]
    public override required string SchemaType { get; init; } = "integer";

    [JsonPropertyName("minimum")]
    public long? Minimum { get; init; }

    [JsonPropertyName("maximum")]
    public long? Maximum { get; init; }

    [JsonPropertyName("multipleOf")]
    public long? MultipleOf { get; init; }
}
