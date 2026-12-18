using Serenity.WebOfThings.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

[JsonConverter(typeof(DataSchemaJsonConverter))]
public abstract record DataSchema
{
    [JsonPropertyName("type")]
    public abstract string SchemaType { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("unit")]
    public string? Unit { get; init; }

    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    [JsonPropertyName("writeOnly")]
    public bool? WriteOnly { get; init; }

    [JsonPropertyName("const")]
    public JsonElement? Const { get; init; }

    [JsonPropertyName("default")]
    public JsonElement? Default { get; init; }

    [JsonPropertyName("enum")]
    public IReadOnlyList<JsonElement>? Enum { get; init; }

    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
