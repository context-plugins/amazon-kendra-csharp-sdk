using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record MemberUser
{
    /// <summary>
    /// The identifier of the user you want to map to a group.
    /// </summary>
    [JsonPropertyName("UserId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
