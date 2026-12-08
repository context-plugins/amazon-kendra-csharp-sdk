using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record GetQuerySuggestionsRequest
{
    /// <summary>
    /// The identifier of the index you want to get query suggestions from.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The text of a user's query to generate query suggestions. A query is suggested if the query prefix matches what a user starts to type as their query. Amazon Kendra does not show any suggestions if a user types fewer than two characters or more than 60 characters. A query must also have at least one search result and contain at least one word of more than four characters.
    /// </summary>
    [JsonPropertyName("QueryText")]
    public required string QueryText
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The maximum number of query suggestions you want to show to your users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSuggestionsCount")]
    public int? MaxSuggestionsCount { get; init; }

    /// <summary>
    /// The suggestions type to base query suggestions on. The suggestion types are query history or document fields/attributes. You can set one type or the other. If you set query history as your suggestions type, Amazon Kendra suggests queries relevant to your users based on popular queries in the query history. If you set document fields/attributes as your suggestions type, Amazon Kendra suggests queries relevant to your users based on the contents of document fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuggestionTypes")]
    public IReadOnlyList<SuggestionType>? SuggestionTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeSuggestionsConfig")]
    public AttributeSuggestionsGetConfig? AttributeSuggestionsConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetQuerySuggestionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && QueryText.ValueEquals(other.QueryText)
            && MaxSuggestionsCount.ValueEquals(other.MaxSuggestionsCount)
            && SuggestionTypes.ValueEquals(other.SuggestionTypes)
            && AttributeSuggestionsConfig.ValueEquals(other.AttributeSuggestionsConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(QueryText);
        hash.AddValue(MaxSuggestionsCount);
        hash.AddValue(SuggestionTypes);
        hash.AddValue(AttributeSuggestionsConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
