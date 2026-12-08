using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record UpdateFeaturedResultsSetRequest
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
    /// The identifier of the set of featured results that you want to update.
    /// </summary>
    [JsonPropertyName("FeaturedResultsSetId")]
    public required string FeaturedResultsSetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A new name for the set of featured results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedResultsSetName")]
    public string? FeaturedResultsSetName { get; init; }

    /// <summary>
    /// A new description for the set of featured results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// You can set the status to ACTIVE or INACTIVE. When the value is ACTIVE, featured results are ready for use. You can still configure your settings before setting the status to ACTIVE. The queries you specify for featured results must be unique per featured results set for each index, whether the status is ACTIVE or INACTIVE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusUpdateFeaturedResultsSetRequest? Status { get; init; }

    /// <summary>
    /// A list of queries for featuring results. For more information on the list of queries, see FeaturedResultsSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryTexts")]
    public IReadOnlyList<string>? QueryTexts { get; init; }

    /// <summary>
    /// A list of document IDs for the documents you want to feature at the top of the search results page. For more information on the list of featured documents, see FeaturedResultsSet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedDocuments")]
    public IReadOnlyList<FeaturedDocument>? FeaturedDocuments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateFeaturedResultsSetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && FeaturedResultsSetId.ValueEquals(other.FeaturedResultsSetId)
            && FeaturedResultsSetName.ValueEquals(other.FeaturedResultsSetName)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && QueryTexts.ValueEquals(other.QueryTexts)
            && FeaturedDocuments.ValueEquals(other.FeaturedDocuments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(FeaturedResultsSetId);
        hash.AddValue(FeaturedResultsSetName);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(QueryTexts);
        hash.AddValue(FeaturedDocuments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
