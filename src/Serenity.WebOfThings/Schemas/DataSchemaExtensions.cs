using Serenity.WebOfThings.Affordances;
using Serenity.WebOfThings.Forms;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Schemas;

/// <summary>
/// Extension methods for <see cref="DataSchema"/> and related types.
/// </summary>
public static class DataSchemaExtensions
{
    // Extension methods for DataSchema – converted from custom syntax
    extension(DataSchema schema)
    {
        public static StringSchema FromEnum<TEnum>(
            string? title = null,
            string? description = null,
            TEnum? @default = null,
            bool? readOnly = null)
            where TEnum : struct, Enum
        {
            var names = Enum.GetNames<TEnum>();
            var enumElements = names.Select(n => JsonSerializer.SerializeToElement(n)).ToArray();

            JsonElement? defaultElement = @default.HasValue
                ? JsonSerializer.SerializeToElement(@default.Value.ToString())
                : null;

            return new StringSchema
            {
                SchemaType = "string",
                Title = title,
                Description = description,
                ReadOnly = readOnly,
                Default = defaultElement,
                Enum = enumElements
            };
        }

        public static StringSchema StringEnum(
            IEnumerable<string> allowedValues,
            string? title = null,
            string? description = null,
            string? @default = null,
            bool? readOnly = null)
        {
            var elements = allowedValues.Select(v => JsonSerializer.SerializeToElement(v)).ToArray();
            return new StringSchema
            {
                SchemaType = "string",
                Title = title,
                Description = description,
                ReadOnly = readOnly,
                Default = @default is null ? null : JsonSerializer.SerializeToElement(@default),
                Enum = elements
            };
        }


        public static DataSchema FromType<T>(string? title = null, string? description = null) =>
            FromType(typeof(T), title, description, visited: []);

        public static DataSchema FromType(Type type, string? title = null, string? description = null) =>
            FromType(type, title, description, visited: []);




        private static DataSchema FromType(
            Type type,
            string? title,
            string? description,
            HashSet<Type> visited)
        {
            var nonNullable = Nullable.GetUnderlyingType(type) ?? type;

            if (nonNullable.IsEnum)
            {
                var names = Enum.GetNames(nonNullable);
                return new StringSchema
                {
                    SchemaType = "string",
                    Title = title,
                    Description = description,
                    Enum = names.Select(n => JsonSerializer.SerializeToElement(n)).ToArray()
                };
            }

            if (nonNullable == typeof(bool))
                return new BooleanSchema { SchemaType = "boolean", Title = title, Description = description };

            if (nonNullable == typeof(string) || nonNullable == typeof(Uri) || nonNullable == typeof(DateTimeOffset))
                return new StringSchema { SchemaType = "string", Title = title, Description = description };

            if (nonNullable == typeof(byte) || nonNullable == typeof(sbyte) ||
                nonNullable == typeof(short) || nonNullable == typeof(ushort) ||
                nonNullable == typeof(int) || nonNullable == typeof(uint) ||
                nonNullable == typeof(long) || nonNullable == typeof(ulong))
                return new IntegerSchema { SchemaType = "integer", Title = title, Description = description };

            if (nonNullable == typeof(float) || nonNullable == typeof(double) || nonNullable == typeof(decimal)
                || nonNullable == typeof(Decimal32) || nonNullable == typeof(Decimal64) || nonNullable == typeof(Decimal128)
                || nonNullable == typeof(BigInteger))
                return new NumberSchema { SchemaType = "number", Title = title, Description = description };

            if (nonNullable.IsArray)
            {
                var elemType = nonNullable.GetElementType()!;
                return new ArraySchema
                {
                    SchemaType = "array",
                    Title = title,
                    Description = description,
                    Items = FromType(elemType, null, null, visited)
                };
            }

            if (nonNullable.IsGenericType &&
                (nonNullable.GetGenericTypeDefinition() == typeof(IReadOnlyList<>) ||
                 nonNullable.GetGenericTypeDefinition() == typeof(List<>) ||
                 nonNullable.GetGenericTypeDefinition() == typeof(IEnumerable<>)))
            {
                var elemType = nonNullable.GetGenericArguments()[0];
                return new ArraySchema
                {
                    SchemaType = "array",
                    Title = title,
                    Description = description,
                    Items = FromType(elemType, null, null, visited)
                };
            }

            if (!visited.Add(nonNullable))
                return new ObjectSchema { SchemaType = "object", Title = title, Description = description };

            try
            {
                var props = new Dictionary<string, DataSchema>();
                var required = new List<string>();

                foreach (var prop in nonNullable.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (prop.GetIndexParameters().Length > 0)
                        continue;

                    var jsonName = prop.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
                        ?? JsonNamingPolicy.CamelCase.ConvertName(prop.Name);

                    var propDesc = prop.GetCustomAttribute<DescriptionAttribute>()?.Description;
                    var _schema = FromType(prop.PropertyType, null, propDesc, visited);

                    if (prop.GetCustomAttribute<RangeAttribute>() is { } range)
                    {
                        //schema = ApplyRange(schema, range.Minimum, range.Maximum);
                    }

                    if (_schema is StringSchema strSchema)
                    {
                        var minLen = prop.GetCustomAttribute<MinLengthAttribute>()?.Length;
                        var maxLen = prop.GetCustomAttribute<MaxLengthAttribute>()?.Length;
                        if (minLen is not null || maxLen is not null)
                        {
                            strSchema = strSchema with
                            {
                                MinLength = minLen ?? strSchema.MinLength,
                                MaxLength = maxLen ?? strSchema.MaxLength
                            };
                            _schema = strSchema;
                        }
                    }

                    props[jsonName] = _schema;

                    if (prop.GetCustomAttribute<RequiredAttribute>() is not null)
                        required.Add(jsonName);
                }

                return new ObjectSchema
                {
                    SchemaType = "object",
                    Title = title,
                    Description = description,
                    Properties = props.Count > 0 ? props : null,
                    Required = required.Count > 0 ? required : null
                };
            }
            finally
            {
                visited.Remove(nonNullable);
            }
        }
    }

    private static DataSchema ApplyRange(DataSchema schema, object min, object max) => schema switch
    {
        IntegerSchema intSchema => intSchema with
        {
            Minimum = Convert.ToInt64(min),
            Maximum = Convert.ToInt64(max)
        },
        NumberSchema numSchema => numSchema with
        {
            Minimum = Convert.ToDouble(min),
            Maximum = Convert.ToDouble(max)
        },
        _ => schema
    };

    extension<TSchema>(TSchema schema) where TSchema : DataSchema
    {
        public TSchema WithDefault<TValue>(TValue value)
            => schema with { Default = JsonSerializer.SerializeToElement(value) };

        public TSchema WithConst<TValue>(TValue value)
            => schema with { Const = JsonSerializer.SerializeToElement(value) };

        public TSchema WithUnit(string unit)
            => schema with { Unit = unit };

        public TSchema AsReadOnly(bool readOnly = true)
            => schema with { ReadOnly = readOnly };

        public TSchema AsWriteOnly(bool writeOnly = true)
            => schema with { WriteOnly = writeOnly };

        internal TSchema WithUnitIfNotNull(string? unit)
            => unit is null ? schema : schema.WithUnit(unit);
    }

    extension(NumberSchema schema)
    {
        public NumberSchema WithRange(double? minimum = null, double? maximum = null)
            => schema with { Minimum = minimum ?? schema.Minimum, Maximum = maximum ?? schema.Maximum };
    }

    extension(IntegerSchema schema)
    {
        public IntegerSchema WithRange(long? minimum = null, long? maximum = null)
            => schema with { Minimum = minimum ?? schema.Minimum, Maximum = maximum ?? schema.Maximum };
    }

    extension(StringSchema schema)
    {
        public StringSchema WithLength(int? minLength = null, int? maxLength = null)
            => schema with { MinLength = minLength ?? schema.MinLength, MaxLength = maxLength ?? schema.MaxLength };

        public StringSchema WithPattern(string pattern)
            => schema with { Pattern = pattern };
    }

    extension(ObjectSchema schema)
    {
        public ObjectSchema WithField(
        string fieldName,
        DataSchema fieldSchema,
        bool required = false)
        {
            var props = schema.Properties is null
                ? new Dictionary<string, DataSchema>()
                : new Dictionary<string, DataSchema>(schema.Properties);

            props[fieldName] = fieldSchema;

            var req = schema.Required?.ToList() ?? [];
            if (required && !req.Contains(fieldName, StringComparer.Ordinal))
                req.Add(fieldName);

            return schema with
            {
                Properties = props,
                Required = req.Count > 0 ? req : null
            };
        }
    }

    extension(PropertyAffordance property)
    {
        public PropertyAffordance WithForm(Form form)
        {
            var forms = property.Forms.ToList();
            forms.Add(form);
            return property with { Forms = forms };
        }
    }

    extension<TAffordance>(TAffordance affordance) where TAffordance : InteractionAffordance
    {
        public TAffordance WithForm(Form form)
        {
            var forms = affordance.Forms.ToList();
            forms.Add(form);
            return affordance with { Forms = forms };
        }

        public TAffordance WithUriVariable(
            string variableName,
            DataSchema schema)
        {
            var vars = affordance.UriVariables is null
                ? new Dictionary<string, DataSchema>()
                : new Dictionary<string, DataSchema>(affordance.UriVariables);

            vars[variableName] = schema;
            return affordance with { UriVariables = vars };
        }
    }

    extension(DataSchema schema)
    {
        public PropertyAffordance AsProperty(
        string href,
        FormOperation operations = FormOperation.ReadProperty,
        bool? observable = null,
        string contentType = "application/json")
            => new()
            {
                SchemaType = schema.SchemaType,
                Title = schema.Title,
                Description = schema.Description,
                Unit = schema.Unit,
                ReadOnly = schema.ReadOnly,
                WriteOnly = schema.WriteOnly,
                Const = schema.Const,
                Default = schema.Default,
                Enum = schema.Enum,
                Observable = observable ?? (operations.HasFlag(FormOperation.ObserveProperty) ? true : null),
                ExtensionData = schema.ExtensionData,
                Forms =
                    [
                        new Form
                        {
                            Href = href,
                            ContentType = contentType,
                            Op = operations.ToOpList()
                        }
                    ]
            };

        public PropertyAffordance AsProperty(
            string href,
            bool readable,
            bool writable = false,
            bool observable = false,
            string contentType = "application/json") =>
            schema.AsProperty(
                href,
                FormOperationExtensions.FromPropertyAccess(readable, writable, observable),
                observable: observable ? true : null,
                contentType: contentType);
    }

    public static ActionAffordance Action(
        string href,
        string? title = null,
        string? description = null,
        DataSchema? input = null,
        DataSchema? output = null,
        bool? safe = null,
        bool? idempotent = null,
        string contentType = "application/json") =>
        new()
        {
            Title = title,
            Description = description,
            Input = input,
            Output = output,
            Safe = safe,
            Idempotent = idempotent,
            Forms = [FormExtensions.Invoke(href, contentType)]
        };

    public static EventAffordance Event(
        string href,
        DataSchema? data = null,
        string? title = null,
        string? description = null,
        DataSchema? subscription = null,
        DataSchema? cancellation = null,
        string contentType = "application/json") =>
        new()
        {
            Title = title,
            Description = description,
            Subscription = subscription,
            Data = data,
            Cancellation = cancellation,
            Forms = [FormExtensions.Subscribe(href, contentType)]
        };





    extension(InteractionAffordance affordance)
    {
        public IReadOnlyList<string> FindUnboundUriVariables()
        {
            var declared = affordance.UriVariables?.Keys.ToHashSet(StringComparer.Ordinal) ?? [];
            var missing = new HashSet<string>(StringComparer.Ordinal);

            foreach (var form in affordance.Forms)
            {
                var span = form.Href.AsSpan();
                while (true)
                {
                    int start = span.IndexOf('{');
                    if (start < 0) break;

                    span = span[(start + 1)..];
                    int end = span.IndexOf('}');
                    if (end < 0) break;

                    var inner = span[..end].Trim();
                    if (inner.Length > 0 && inner[0] is '+' or '#' or '.' or '/' or ';' or '?' or '&')
                        inner = inner[1..];

                    foreach (var range in inner.Split(','))
                    {
                        var name = inner[range].Trim().ToString();
                        if (name.Length > 0 && !declared.Contains(name))
                            missing.Add(name);
                    }

                    span = span[(end + 1)..];
                }
            }

            return [.. missing];
        }
    }
}
