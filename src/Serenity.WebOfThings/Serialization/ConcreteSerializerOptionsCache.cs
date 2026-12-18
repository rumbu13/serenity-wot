using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Serenity.WebOfThings.Serialization;

internal static class ConcreteSerializerOptionsCache
{
    private static readonly ConditionalWeakTable<JsonSerializerOptions, JsonSerializerOptions> Cache = new();

    public static JsonSerializerOptions ForConcrete(this JsonSerializerOptions source) =>
        Cache.GetValue(source, static src => new JsonSerializerOptions
        {
            WriteIndented = src.WriteIndented,
            DefaultIgnoreCondition = src.DefaultIgnoreCondition,
            PropertyNamingPolicy = src.PropertyNamingPolicy,
            DictionaryKeyPolicy = src.DictionaryKeyPolicy,
            NumberHandling = src.NumberHandling,
            Encoder = src.Encoder
        });
}
