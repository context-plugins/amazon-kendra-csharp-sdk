using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ListThesauriResponse
{
    /// <summary>
    /// If the response is truncated, Amazon Kendra returns this token that you can use in the subsequent request to retrieve the next set of thesauri.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// An array of summary information for a thesaurus or multiple thesauri.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThesaurusSummaryItems")]
    public IReadOnlyList<ThesaurusSummary>? ThesaurusSummaryItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListThesauriResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && ThesaurusSummaryItems.ValueEquals(other.ThesaurusSummaryItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(ThesaurusSummaryItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
