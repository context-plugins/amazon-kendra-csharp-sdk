using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record AdditionalResultAttribute
{
    /// <summary>
    /// The key that identifies the attribute.
    /// </summary>
    [JsonPropertyName("Key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the Value property.
    /// </summary>
    [JsonPropertyName("ValueType")]
    public string ValueType { get; } = "TEXT_WITH_HIGHLIGHTS_VALUE";

    [JsonPropertyName("Value")]
    public required AdditionalResultAttributeValue Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
