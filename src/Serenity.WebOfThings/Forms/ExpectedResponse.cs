using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Serenity.WebOfThings.Forms;

public sealed record ExpectedResponse
{
    [JsonPropertyName("contentType")]
    public required string ContentType { get; init; }
}