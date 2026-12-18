using Serenity.WebOfThings.Security;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Serialization;

public sealed class SecuritySchemeJsonConverter : JsonConverter<SecurityScheme>
{
    public override SecurityScheme? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("scheme", out var schemeProp) || schemeProp.ValueKind != JsonValueKind.String)
            throw new JsonException("SecurityScheme JSON object is missing a string 'scheme' discriminator.");

        var scheme = schemeProp.GetString();
        var concreteOpts = options.ForConcrete();

        return scheme switch
        {
            "nosec" => root.Deserialize<NoSecurityScheme>(concreteOpts),
            "basic" => root.Deserialize<BasicSecurityScheme>(concreteOpts),
            "bearer" => root.Deserialize<BearerSecurityScheme>(concreteOpts),
            "apikey" => root.Deserialize<ApiKeySecurityScheme>(concreteOpts),
            _ => throw new JsonException($"Unsupported SecurityScheme 'scheme': '{scheme}'.")
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        SecurityScheme value,
        JsonSerializerOptions options)
    {
        var concreteOpts = options.ForConcrete();
        switch (value)
        {
            case NoSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            case BasicSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            case BearerSecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            case ApiKeySecurityScheme scheme:
                JsonSerializer.Serialize(writer, scheme, concreteOpts);
                break;
            default:
                throw new JsonException($"Unsupported SecurityScheme runtime type: {value.GetType().Name}");
        }
    }
}