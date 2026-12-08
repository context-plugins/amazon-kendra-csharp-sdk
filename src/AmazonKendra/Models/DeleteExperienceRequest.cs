using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DeleteExperienceRequest
{
    /// <summary>
    /// The identifier of your Amazon Kendra experience you want to delete.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the index for your Amazon Kendra experience.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
