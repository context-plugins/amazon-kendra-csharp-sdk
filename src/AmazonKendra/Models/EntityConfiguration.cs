using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record EntityConfiguration
{
    /// <summary>
    /// The identifier of a user or group in your IAM Identity Center identity source. For example, a user ID could be an email.
    /// </summary>
    [JsonPropertyName("EntityId")]
    public required string EntityId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether you are configuring a User or a Group.
    /// </summary>
    [JsonPropertyName("EntityType")]
    public required EntityType EntityType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
