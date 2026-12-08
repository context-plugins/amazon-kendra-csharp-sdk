using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record FeaturedResultsSetSummary
{
    /// <summary>
    /// The identifier of the set of featured results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedResultsSetId")]
    public string? FeaturedResultsSetId { get; init; }

    /// <summary>
    /// The name for the set of featured results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedResultsSetName")]
    public string? FeaturedResultsSetName { get; init; }

    /// <summary>
    /// The current status of the set of featured results. When the value is ACTIVE, featured results are ready for use. You can still configure your settings before setting the status to ACTIVE. You can set the status to ACTIVE or INACTIVE using the UpdateFeaturedResultsSet API. The queries you specify for featured results must be unique per featured results set for each index, whether the status is ACTIVE or INACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsKendraFrontendServiceFeaturedResultsSetApi? Status { get; init; }

    /// <summary>
    /// The Unix timestamp when the set of featured results was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTimestamp")]
    public int? LastUpdatedTimestamp { get; init; }

    /// <summary>
    /// The Unix timestamp when the set of featured results was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTimestamp")]
    public int? CreationTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
