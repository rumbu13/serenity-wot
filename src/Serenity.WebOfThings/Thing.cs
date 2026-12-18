using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Forms;
using Serenity.WebOfThings.Links;
using Serenity.WebOfThings.Security;
using Serenity.WebOfThings.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings;

public sealed record Thing
{
    [JsonPropertyName("@context")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string> Context { get; init; } = ["https://www.w3.org/2022/wot/td/v2"];

    [JsonPropertyName("@type")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public IReadOnlyList<string>? Type { get; init; }

    [JsonPropertyName("id")]
    public Uri? Id { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("titles")]
    public IDictionary<string, string>? Titles { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("descriptions")]
    public IDictionary<string, string>? Descriptions { get; init; }

    [JsonPropertyName("base")]
    public Uri? Base { get; init; }

    [JsonPropertyName("version")]
    public VersionInfo? Version { get; init; }

    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    [JsonPropertyName("modified")]
    public DateTimeOffset? Modified { get; init; }

    [JsonPropertyName("support")]
    public string? Support { get; init; }

    [JsonPropertyName("securityDefinitions")]
    public required IDictionary<string, SecurityScheme> SecurityDefinitions { get; init; }

    [JsonPropertyName("security")]
    [JsonConverter(typeof(SingleOrArrayStringConverter))]
    public required IReadOnlyList<string> Security { get; init; }

    [JsonPropertyName("properties")]
    public IDictionary<string, PropertyAffordance>? Properties { get; init; }

    [JsonPropertyName("actions")]
    public IDictionary<string, ActionAffordance>? Actions { get; init; }

    [JsonPropertyName("events")]
    public IDictionary<string, EventAffordance>? Events { get; init; }

    [JsonPropertyName("links")]
    public IReadOnlyList<Link>? Links { get; init; }

    [JsonPropertyName("forms")]
    public IReadOnlyList<Form>? Forms { get; init; }

    [JsonExtensionData]
    public IDictionary<string, JsonElement>? ExtensionData { get; init; }
}
