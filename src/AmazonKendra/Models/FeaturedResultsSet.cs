using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record FeaturedResultsSet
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
    /// The description for the set of featured results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current status of the set of featured results. When the value is ACTIVE, featured results are ready for use. You can still configure your settings before setting the status to ACTIVE. You can set the status to ACTIVE or INACTIVE using the UpdateFeaturedResultsSet API. The queries you specify for featured results must be unique per featured results set for each index, whether the status is ACTIVE or INACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsKendraFrontendServiceFeaturedResultsSetApi? Status { get; init; }

    /// <summary>
    /// The list of queries for featuring results. Specific queries are mapped to specific documents for featuring in the results. If a query contains an exact match, then one or more specific documents are featured in the results. The exact match applies to the full query. For example, if you only specify 'Kendra', queries such as 'How does kendra semantically rank results?' will not render the featured results. Featured results are designed for specific queries, rather than queries that are too broad in scope.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryTexts")]
    public IReadOnlyList<string>? QueryTexts { get; init; }

    /// <summary>
    /// The list of document IDs for the documents you want to feature at the top of the search results page. You can use the Query API to search for specific documents with their document IDs included in the result items, or you can use the console. You can add up to four featured documents. You can request to increase this limit by contacting Support. Specific queries are mapped to specific documents for featuring in the results. If a query contains an exact match, then one or more specific documents are featured in the results. The exact match applies to the full query. For example, if you only spe
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedDocuments")]
    public IReadOnlyList<FeaturedDocument>? FeaturedDocuments { get; init; }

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

    public virtual bool Equals(FeaturedResultsSet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FeaturedResultsSetId.ValueEquals(other.FeaturedResultsSetId)
            && FeaturedResultsSetName.ValueEquals(other.FeaturedResultsSetName)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && QueryTexts.ValueEquals(other.QueryTexts)
            && FeaturedDocuments.ValueEquals(other.FeaturedDocuments)
            && LastUpdatedTimestamp.ValueEquals(other.LastUpdatedTimestamp)
            && CreationTimestamp.ValueEquals(other.CreationTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FeaturedResultsSetId);
        hash.AddValue(FeaturedResultsSetName);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(QueryTexts);
        hash.AddValue(FeaturedDocuments);
        hash.AddValue(LastUpdatedTimestamp);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
