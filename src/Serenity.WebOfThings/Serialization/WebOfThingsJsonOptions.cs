using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Serialization;

public static class WebOfThingsJsonOptions
{
    public static JsonSerializerOptions Default { get; } = CreateDefault();

    public static JsonSerializerOptions CreateDefault() => new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}
