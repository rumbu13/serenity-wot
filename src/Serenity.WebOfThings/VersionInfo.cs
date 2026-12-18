using System.Text.Json.Serialization;

namespace Serenity.WebOfThings;

public sealed record VersionInfo
{
    [JsonPropertyName("instance")]
    public required string Instance { get; init; }

    [JsonPropertyName("model")]
    public string? Model { get; init; }
}
