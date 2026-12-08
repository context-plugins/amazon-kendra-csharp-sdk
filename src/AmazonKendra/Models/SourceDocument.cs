using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SourceDocument
{
    /// <summary>
    /// The identifier of the document used for a query suggestion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentId")]
    public string? DocumentId { get; init; }

    /// <summary>
    /// The document fields/attributes used for a query suggestion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuggestionAttributes")]
    public IReadOnlyList<string>? SuggestionAttributes { get; init; }

    /// <summary>
    /// The additional fields/attributes to include in the response. You can use additional fields to provide extra information in the response. Additional fields are not used to based suggestions on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAttributes")]
    public IReadOnlyList<DocumentAttribute>? AdditionalAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SourceDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentId.ValueEquals(other.DocumentId)
            && SuggestionAttributes.ValueEquals(other.SuggestionAttributes)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentId);
        hash.AddValue(SuggestionAttributes);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
