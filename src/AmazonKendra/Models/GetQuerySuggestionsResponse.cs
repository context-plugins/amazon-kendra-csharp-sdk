using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record GetQuerySuggestionsResponse
{
    /// <summary>
    /// The identifier for a list of query suggestions for an index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuerySuggestionsId")]
    public string? QuerySuggestionsId { get; init; }

    /// <summary>
    /// A list of query suggestions for an index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Suggestions")]
    public IReadOnlyList<Suggestion>? Suggestions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetQuerySuggestionsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QuerySuggestionsId.ValueEquals(other.QuerySuggestionsId)
            && Suggestions.ValueEquals(other.Suggestions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QuerySuggestionsId);
        hash.AddValue(Suggestions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
