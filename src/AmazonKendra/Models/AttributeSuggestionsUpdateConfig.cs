using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record AttributeSuggestionsUpdateConfig
{
    /// <summary>
    /// The list of fields/attributes that you want to set as suggestible for query suggestions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuggestableConfigList")]
    public IReadOnlyList<SuggestableConfig>? SuggestableConfigList { get; init; }

    /// <summary>
    /// You can set the mode to ACTIVE or INACTIVE. You must also set SuggestionTypes as either QUERY or DOCUMENT_ATTRIBUTES and then call GetQuerySuggestions. If Mode to use query history is set to ENABLED when calling UpdateQuerySuggestionsConfig and AttributeSuggestionsMode to use fields/attributes is set to ACTIVE, and you haven't set your SuggestionTypes preference to DOCUMENT_ATTRIBUTES, then Amazon Kendra uses the query history.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeSuggestionsMode")]
    public AttributeSuggestionsModeAttributeSuggestionsUpdateConfig? AttributeSuggestionsMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeSuggestionsUpdateConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuggestableConfigList.ValueEquals(other.SuggestableConfigList)
            && AttributeSuggestionsMode.ValueEquals(other.AttributeSuggestionsMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuggestableConfigList);
        hash.AddValue(AttributeSuggestionsMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
