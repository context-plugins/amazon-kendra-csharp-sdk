using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record AttributeSuggestionsGetConfig
{
    /// <summary>
    /// The list of document field/attribute keys or field names to use for query suggestions. If the content within any of the fields match what your user starts typing as their query, then the field content is returned as a query suggestion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuggestionAttributes")]
    public IReadOnlyList<string>? SuggestionAttributes { get; init; }

    /// <summary>
    /// The list of additional document field/attribute keys or field names to include in the response. You can use additional fields to provide extra information in the response. Additional fields are not used to based suggestions on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalResponseAttributes")]
    public IReadOnlyList<string>? AdditionalResponseAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeFilter")]
    public AttributeFilter? AttributeFilter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserContext")]
    public UserContext? UserContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeSuggestionsGetConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuggestionAttributes.ValueEquals(other.SuggestionAttributes)
            && AdditionalResponseAttributes.ValueEquals(other.AdditionalResponseAttributes)
            && AttributeFilter.ValueEquals(other.AttributeFilter)
            && UserContext.ValueEquals(other.UserContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuggestionAttributes);
        hash.AddValue(AdditionalResponseAttributes);
        hash.AddValue(AttributeFilter);
        hash.AddValue(UserContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
