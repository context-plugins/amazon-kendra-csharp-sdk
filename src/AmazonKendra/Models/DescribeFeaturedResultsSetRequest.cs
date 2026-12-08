using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DescribeFeaturedResultsSetRequest
{
    /// <summary>
    /// The identifier of the index used for featuring results.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the set of featured results that you want to get information on.
    /// </summary>
    [JsonPropertyName("FeaturedResultsSetId")]
    public required string FeaturedResultsSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
