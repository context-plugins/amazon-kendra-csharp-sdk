using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record BatchDeleteFeaturedResultsSetError
{
    /// <summary>
    /// The identifier of the set of featured results that couldn't be removed from the index.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The error code for why the set of featured results couldn't be removed from the index.
    /// </summary>
    [JsonPropertyName("ErrorCode")]
    public required ErrorCodeAwsKendraFrontendServiceFeaturedResultsSetApi ErrorCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An explanation for why the set of featured results couldn't be removed from the index.
    /// </summary>
    [JsonPropertyName("ErrorMessage")]
    public required string ErrorMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
