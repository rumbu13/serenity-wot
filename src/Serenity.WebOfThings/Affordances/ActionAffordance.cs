using Serenity.WebOfThings.Schemas;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Affordances;

public sealed record ActionAffordance : InteractionAffordance
{
    [JsonPropertyName("input")]
    public DataSchema? Input { get; init; }

    [JsonPropertyName("output")]
    public DataSchema? Output { get; init; }

    [JsonPropertyName("safe")]
    public bool? Safe { get; init; }

    [JsonPropertyName("idempotent")]
    public bool? Idempotent { get; init; }

    [JsonPropertyName("synchronous")]
    public bool? Synchronous { get; init; }
}
