using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SubmitFeedbackRequest
{
    /// <summary>
    /// The identifier of the index that was queried.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the specific query for which you are submitting feedback. The query ID is returned in the response to the Query API.
    /// </summary>
    [JsonPropertyName("QueryId")]
    public required string QueryId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Tells Amazon Kendra that a particular search result link was chosen by the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClickFeedbackItems")]
    public IReadOnlyList<ClickFeedback>? ClickFeedbackItems { get; init; }

    /// <summary>
    /// Provides Amazon Kendra with relevant or not relevant feedback for whether a particular item was relevant to the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RelevanceFeedbackItems")]
    public IReadOnlyList<RelevanceFeedback>? RelevanceFeedbackItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubmitFeedbackRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && QueryId.ValueEquals(other.QueryId)
            && ClickFeedbackItems.ValueEquals(other.ClickFeedbackItems)
            && RelevanceFeedbackItems.ValueEquals(other.RelevanceFeedbackItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(QueryId);
        hash.AddValue(ClickFeedbackItems);
        hash.AddValue(RelevanceFeedbackItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
