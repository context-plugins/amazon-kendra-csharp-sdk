using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ListRescoreExecutionPlansResponse
{
    /// <summary>
    /// An array of summary information for one or more rescore execution plans.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SummaryItems")]
    public IReadOnlyList<RescoreExecutionPlanSummary>? SummaryItems { get; init; }

    /// <summary>
    /// If the response is truncated, Amazon Kendra Intelligent Ranking returns a pagination token in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListRescoreExecutionPlansResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SummaryItems.ValueEquals(other.SummaryItems)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SummaryItems);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
