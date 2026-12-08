using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record RelevanceFeedback
{
    /// <summary>
    /// The identifier of the search result that the user provided relevance feedback for.
    /// </summary>
    [JsonPropertyName("ResultId")]
    public required string ResultId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the document was relevant or not relevant to the search.
    /// </summary>
    [JsonPropertyName("RelevanceValue")]
    public required RelevanceValue RelevanceValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
