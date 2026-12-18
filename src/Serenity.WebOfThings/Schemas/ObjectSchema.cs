using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

public sealed record ObjectSchema : DataSchema
{
    [JsonPropertyName("type")]
    public override required string SchemaType { get; init; } = "object";

    [JsonPropertyName("properties")]
    public IDictionary<string, DataSchema>? Properties { get; init; }

    [JsonPropertyName("required")]
    public IReadOnlyList<string>? Required { get; init; }
}
