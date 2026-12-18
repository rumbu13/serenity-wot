using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

public sealed record BooleanSchema : DataSchema
{
    [JsonPropertyName("type")]
    public override required string SchemaType { get; init; } = "boolean";
}
