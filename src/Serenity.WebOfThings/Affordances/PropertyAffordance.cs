using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Serialization;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Affordances;



public sealed record PropertyAffordance : DataSchema, IInteractionAffordance
{
    public override required string SchemaType { get; init; }

    [JsonPropertyName("@type")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string>? Type { get; init; }

    [JsonPropertyName("titles")]
    public IDictionary<string, string>? Titles { get; init; }

    [JsonPropertyName("descriptions")]
    public IDictionary<string, string>? Descriptions { get; init; }

    [JsonPropertyName("forms")]
    public required IReadOnlyList<Form> Forms { get; init; }

    [JsonPropertyName("uriVariables")]
    public IDictionary<string, DataSchema>? UriVariables { get; init; }

    [JsonPropertyName("observable")]
    public bool? Observable { get; init; }
}
