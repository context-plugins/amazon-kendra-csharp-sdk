using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record DescribeFeaturedResultsSetResponse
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
    /// The list of queries for featuring results. For more information on the list of queries, see FeaturedResultsSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryTexts")]
    public IReadOnlyList<string>? QueryTexts { get; init; }

    /// <summary>
    /// The list of document IDs for the documents you want to feature with their metadata information. For more information on the list of featured documents, see FeaturedResultsSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedDocumentsWithMetadata")]
    public IReadOnlyList<FeaturedDocumentWithMetadata>? FeaturedDocumentsWithMetadata { get; init; }

    /// <summary>
    /// The list of document IDs that don't exist but you have specified as featured documents. Amazon Kendra cannot feature these documents if they don't exist in the index. You can check the status of a document and its ID or check for documents with status errors using the BatchGetDocumentStatus API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedDocumentsMissing")]
    public IReadOnlyList<FeaturedDocumentMissing>? FeaturedDocumentsMissing { get; init; }

    /// <summary>
    /// The timestamp when the set of featured results was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedTimestamp")]
    public int? LastUpdatedTimestamp { get; init; }

    /// <summary>
    /// The Unix timestamp when the set of the featured results was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTimestamp")]
    public int? CreationTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeFeaturedResultsSetResponse? other)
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
            && FeaturedDocumentsWithMetadata.ValueEquals(other.FeaturedDocumentsWithMetadata)
            && FeaturedDocumentsMissing.ValueEquals(other.FeaturedDocumentsMissing)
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
        hash.AddValue(FeaturedDocumentsWithMetadata);
        hash.AddValue(FeaturedDocumentsMissing);
        hash.AddValue(LastUpdatedTimestamp);
        hash.AddValue(CreationTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
