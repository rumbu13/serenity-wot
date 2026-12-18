using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Schemas;
using Serenity.WebOfThings.Security;
using Serenity.WebOfThings.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace Serenity.WebOfThings;

public static class ThingExtensions
{
    /// <summary>
    /// Creates a new <see cref="Thing"/> instance with the specified title and optional identifiers.
    /// </summary>
    public static Thing CreateThing(string title, Uri? id = null, Uri? @base = null)
    {
        return new Thing
        {
            Id = id,
            Title = title,
            Base = @base,
            SecurityDefinitions = new Dictionary<string, SecurityScheme>(),
            Security = []
        };
    }

    // Extension methods for manipulating a Thing instance

    public static Thing WithType(this Thing td, string semanticType)
    {
        var types = td.Type?.ToList() ?? [];
        if (!types.Contains(semanticType))
            types.Add(semanticType);
        return td with { Type = types };
    }

    public static Thing WithTitle(this Thing td, string lang, string value)
    {
        var dict = td.Titles is null
            ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(td.Titles, StringComparer.OrdinalIgnoreCase);
        dict[lang] = value;
        return td with { Titles = dict };
    }

    public static Thing WithDescription(this Thing td, string lang, string value)
    {
        var dict = td.Descriptions is null
            ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(td.Descriptions, StringComparer.OrdinalIgnoreCase);
        dict[lang] = value;
        return td with { Descriptions = dict };
    }

    public static Thing WithVersion(this Thing td, string instance, string? model = null)
        => td with { Version = new VersionInfo { Instance = instance, Model = model } };

    public static Thing WithSecurity(this Thing td, string schemeName, SecurityScheme scheme, bool activate = true)
    {
        var defs = new Dictionary<string, SecurityScheme>(td.SecurityDefinitions)
        {
            [schemeName] = scheme
        };
        var active = td.Security.ToList();
        if (activate && !active.Contains(schemeName))
            active.Add(schemeName);
        return td with { SecurityDefinitions = defs, Security = active };
    }

    public static Thing WithNoSecurity(this Thing td, string schemeName = "nosec_sc")
        => td.WithSecurity(schemeName, new NoSecurityScheme());

    public static Thing WithBasicAuth(this Thing td, string schemeName = "basic_sc", string? description = null, bool activate = true)
        => td.WithSecurity(schemeName, new BasicSecurityScheme { Description = description }, activate);

    public static Thing WithBearerAuth(this Thing td, string schemeName = "bearer_sc", string? format = null, string? alg = null, Uri? authorization = null, string? description = null, bool activate = true)
        => td.WithSecurity(
            schemeName,
            new BearerSecurityScheme
            {
                Format = format,
                Alg = alg,
                Authorization = authorization,
                Description = description
            },
            activate);

    public static Thing WithApiKeyHeader(this Thing td, string headerName, string schemeName = "apikey_sc", string? description = null, bool activate = true)
        => td.WithSecurity(
            schemeName,
            new ApiKeySecurityScheme
            {
                In = "header",
                Name = headerName,
                Description = description
            },
            activate);

    public static Thing WithProperty(this Thing td, string name, PropertyAffordance property)
    {
        var props = td.Properties is null
            ? new Dictionary<string, PropertyAffordance>()
            : new Dictionary<string, PropertyAffordance>(td.Properties);
        props[name] = property;
        return td with { Properties = props };
    }

    public static Thing WithReadProperty<T>(this Thing td, string name, string href, string? title = null, string? unit = null, bool observable = false)
        => td.WithProperty(name, DataSchema.FromType<T>(title: title).AsReadOnly().WithUnitIfNotNull(unit).AsProperty(href, true, false, observable));

    public static Thing WithReadWriteProperty<T>(this Thing td, string name, string href, string? title = null, string? description = null, string? unit = null, bool observable = false)
        => td.WithProperty(
            name,
            (DataSchemaExtensions.FromType<T>(title: title, description: description) with
            {
                Unit = unit,
                ReadOnly = false
            }).AsProperty(href, true, true, observable));

    public static Thing WithWritableProperty<T>(this Thing td, string name, string href, string? title = null, string? description = null, string? unit = null)
        => td.WithProperty(
            name,
            (DataSchemaExtensions.FromType<T>(title: title, description: description) with
            {
                Unit = unit,
                WriteOnly = true
            }).AsProperty(href, false, true, false));

    public static Thing WithAction<TInput, TOutput>(this Thing td, string name, string href, string? title = null, string? description = null, bool? safe = null, bool? idempotent = null)
        => td.WithAction(name, DataSchemaExtensions.Action(href, title, description, DataSchemaExtensions.FromType<TInput>(), DataSchemaExtensions.FromType<TOutput>(), safe, idempotent));

    public static Thing WithAction<TInput>(this Thing td, string name, string href, string? title = null, string? description = null, bool? safe = null, bool? idempotent = null)
        => td.WithAction(name, DataSchemaExtensions.Action(href, title, description, DataSchemaExtensions.FromType<TInput>(), null, safe, idempotent));

    public static Thing WithAction(this Thing td, string name, string href, string? title = null, string? description = null, bool? safe = null, bool? idempotent = null)
        => td.WithAction(name, DataSchemaExtensions.Action(href, title, description, null, null, safe, idempotent));

    public static Thing WithAction(this Thing td, string name, ActionAffordance action)
    {
        var actions = td.Actions is null
            ? new Dictionary<string, ActionAffordance>()
            : new Dictionary<string, ActionAffordance>(td.Actions);
        actions[name] = action;
        return td with { Actions = actions };
    }

    public static Thing WithEvent<TData>(this Thing td, string name, string href, string? title = null, string? description = null)
        => td.WithEvent(name, DataSchemaExtensions.Event(href, DataSchemaExtensions.FromType<TData>(), title, description));

    public static Thing WithEvent(this Thing td, string name, EventAffordance @event)
    {
        var events = td.Events is null
            ? new Dictionary<string, EventAffordance>()
            : new Dictionary<string, EventAffordance>(td.Events);
        events[name] = @event;
        return td with { Events = events };
    }

    public static Thing WithExtension<T>(this Thing td, string key, T value)
    {
        var ext = td.ExtensionData is null
            ? new Dictionary<string, JsonElement>()
            : new Dictionary<string, JsonElement>(td.ExtensionData);
        ext[key] = JsonSerializer.SerializeToElement(value, WebOfThingsJsonOptions.Default);
        return td with { ExtensionData = ext };
    }

    public static bool TryGetExtension<T>(this Thing td, string key, out T? value, JsonSerializerOptions? options = null)
    {
        if (td.ExtensionData is not null && td.ExtensionData.TryGetValue(key, out var element))
        {
            value = element.Deserialize<T>(options ?? WebOfThingsJsonOptions.Default);
            return true;
        }
        value = default;
        return false;
    }

    public static T? GetExtension<T>(this Thing td, string key, JsonSerializerOptions? options = null)
        => td.TryGetExtension<T>(key, out var value, options) ? value : default;
}
