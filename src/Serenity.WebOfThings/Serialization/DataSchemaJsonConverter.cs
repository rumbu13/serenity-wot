using Serenity.WebOfThings.Schemas;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Serialization;

public sealed class DataSchemaJsonConverter : JsonConverter<DataSchema>
{
    public override DataSchema? Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            return null;

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;

        if (!root.TryGetProperty("type", out var typeProp) || typeProp.ValueKind != JsonValueKind.String)
            throw new JsonException("DataSchema JSON object is missing a string 'type' discriminator.");

        var schemaType = typeProp.GetString();
        var concreteOpts = options.ForConcrete();

        return schemaType switch
        {
            "boolean" => root.Deserialize<BooleanSchema>(concreteOpts),
            "string" => root.Deserialize<StringSchema>(concreteOpts),
            "number" => root.Deserialize<NumberSchema>(concreteOpts),
            "integer" => root.Deserialize<IntegerSchema>(concreteOpts),
            "array" => root.Deserialize<ArraySchema>(concreteOpts),
            "object" => root.Deserialize<ObjectSchema>(concreteOpts),
            _ => throw new JsonException($"Unsupported DataSchema 'type': '{schemaType}'.")
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        DataSchema value,
        JsonSerializerOptions options)
    {
        var concreteOpts = options.ForConcrete();
        switch (value)
        {
            case BooleanSchema schema:
                JsonSerializer.Serialize(writer, schema, concreteOpts);
                break;
            case StringSchema schema:
                JsonSerializer.Serialize(writer, schema, concreteOpts);
                break;
            case NumberSchema schema:
                JsonSerializer.Serialize(writer, schema, concreteOpts);
                break;
            case IntegerSchema schema:
                JsonSerializer.Serialize(writer, schema, concreteOpts);
                break;
            case ArraySchema schema:
                JsonSerializer.Serialize(writer, schema, concreteOpts);
                break;
            case ObjectSchema schema:
                JsonSerializer.Serialize(writer, schema, concreteOpts);
                break;
            default:
                throw new JsonException($"Unsupported DataSchema runtime type: {value.GetType().Name}");
        }
    }
}
