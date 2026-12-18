using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Affordances;

public abstract record InteractionAffordance : IInteractionAffordance
{
    [JsonPropertyName("@type")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string>? Type { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("titles")]
    public IDictionary<string, string>? Titles { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("descriptions")]
    public IDictionary<string, string>? Descriptions { get; init; }

    [JsonPropertyName("forms")]
    public required IReadOnlyList<Form> Forms { get; init; }

    [JsonPropertyName("uriVariables")]
    public IDictionary<string, DataSchema>? UriVariables { get; init; }

    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}