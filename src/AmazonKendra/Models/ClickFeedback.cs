using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ClickFeedback
{
    /// <summary>
    /// The identifier of the search result that was clicked.
    /// </summary>
    [JsonPropertyName("ResultId")]
    public required string ResultId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Unix timestamp when the result was clicked.
    /// </summary>
    [JsonPropertyName("ClickTime")]
    public required DateTimeOffset ClickTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
