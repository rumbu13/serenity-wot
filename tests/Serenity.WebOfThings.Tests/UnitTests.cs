using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Security;
using System.Text.Json;

namespace Serenity.WoT.Tests;

public sealed class UnitTests
{
    [Fact]
    public void DataSchema_DeserializesConcreteAndNestedSchemas()
    {
        const string json = """
            {
              "type": "array",
              "minItems": 1,
              "items": {
                "type": "string",
                "minLength": 2
              }
            }
            """;

        var schema = JsonSerializer.Deserialize<DataSchema>(json);

        var array = Assert.IsType<ArraySchema>(schema);
        Assert.Equal(1, array.MinItems);
        var item = Assert.IsType<StringSchema>(array.Items);
        Assert.Equal(2, item.MinLength);
    }

    [Fact]
    public void DataSchema_SerializesConcreteAndNestedSchemas()
    {
        DataSchema schema = new ArraySchema
        {
            SchemaType = "array",
            MinItems = 1,
            Items = new StringSchema
            {
                SchemaType = "string",
                MinLength = 2
            }
        };

        var json = JsonSerializer.Serialize<DataSchema>(schema);
        using var document = JsonDocument.Parse(json);

        Assert.Equal("array", document.RootElement.GetProperty("type").GetString());
        Assert.Equal(1, document.RootElement.GetProperty("minItems").GetInt32());
        Assert.Equal("string", document.RootElement.GetProperty("items").GetProperty("type").GetString());
        Assert.Equal(2, document.RootElement.GetProperty("items").GetProperty("minLength").GetInt32());
    }

    [Fact]
    public void DataSchema_RejectsUnknownDiscriminator()
    {
        var exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<DataSchema>("{\"type\":\"unknown\"}"));

        Assert.Contains("Unsupported DataSchema", exception.Message);
    }

    [Fact]
    public void SecurityScheme_DeserializesConcreteSchemeFromDiscriminator()
    {
        var scheme = JsonSerializer.Deserialize<SecurityScheme>(
            "{\"scheme\":\"basic\",\"in\":\"header\",\"name\":\"Authorization\"}");

        var basic = Assert.IsType<BasicSecurityScheme>(scheme);
        Assert.Equal("header", basic.In);
        Assert.Equal("Authorization", basic.Name);
    }

    [Fact]
    public void SecurityScheme_SerializesConcreteScheme()
    {
        SecurityScheme scheme = new BasicSecurityScheme
        {
            In = "header",
            Name = "Authorization"
        };

        var json = JsonSerializer.Serialize<SecurityScheme>(scheme);
        using var document = JsonDocument.Parse(json);

        Assert.Equal("basic", document.RootElement.GetProperty("scheme").GetString());
        Assert.Equal("header", document.RootElement.GetProperty("in").GetString());
        Assert.Equal("Authorization", document.RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public void SecurityScheme_RejectsUnknownDiscriminator()
    {
        var exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<SecurityScheme>("{\"scheme\":\"unknown\"}"));

        Assert.Contains("Unsupported SecurityScheme", exception.Message);
    }
}
