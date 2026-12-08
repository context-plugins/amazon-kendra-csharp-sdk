using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record JsonTokenTypeConfiguration
{
    /// <summary>
    /// The user name attribute field.
    /// </summary>
    [JsonPropertyName("UserNameAttributeField")]
    public required string UserNameAttributeField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The group attribute field.
    /// </summary>
    [JsonPropertyName("GroupAttributeField")]
    public required string GroupAttributeField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
