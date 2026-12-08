using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record RescoreRequest
{
    /// <summary>
    /// The identifier of the rescore execution plan. A rescore execution plan is an Amazon Kendra Intelligent Ranking resource used for provisioning the Rescore API.
    /// </summary>
    [JsonPropertyName("RescoreExecutionPlanId")]
    public required string RescoreExecutionPlanId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The input query from the search service.
    /// </summary>
    [JsonPropertyName("SearchQuery")]
    public required string SearchQuery
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of documents for Amazon Kendra Intelligent Ranking to rescore or rank on.
    /// </summary>
    [JsonPropertyName("Documents")]
    public required IReadOnlyList<KendraRankingDocument> Documents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RescoreRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RescoreExecutionPlanId.ValueEquals(other.RescoreExecutionPlanId)
            && SearchQuery.ValueEquals(other.SearchQuery)
            && Documents.ValueEquals(other.Documents)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RescoreExecutionPlanId);
        hash.AddValue(SearchQuery);
        hash.AddValue(Documents);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
