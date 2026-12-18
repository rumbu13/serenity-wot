using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

public sealed record NumberSchema : DataSchema
{
    [JsonPropertyName("type")]
    public override required string SchemaType { get; init; } = "number";

    [JsonPropertyName("minimum")]
    public double? Minimum { get; init; }

    [JsonPropertyName("maximum")]
    public double? Maximum { get; init; }

    [JsonPropertyName("multipleOf")]
    public double? MultipleOf { get; init; }
}
