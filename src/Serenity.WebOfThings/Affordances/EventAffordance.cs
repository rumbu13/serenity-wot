using Serenity.WebOfThings.Schemas;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Affordances;

public sealed record EventAffordance : InteractionAffordance
{
    [JsonPropertyName("subscription")]
    public DataSchema? Subscription { get; init; }

    [JsonPropertyName("data")]
    public DataSchema? Data { get; init; }

    [JsonPropertyName("cancellation")]
    public DataSchema? Cancellation { get; init; }
}
