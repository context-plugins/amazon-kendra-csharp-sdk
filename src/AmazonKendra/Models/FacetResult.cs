using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record FacetResult
{
    /// <summary>
    /// The key for the facet values. This is the same as the DocumentAttributeKey provided in the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentAttributeKey")]
    public string? DocumentAttributeKey { get; init; }

    /// <summary>
    /// The data type of the facet value. This is the same as the type defined for the index field when it was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentAttributeValueType")]
    public DocumentAttributeValueType? DocumentAttributeValueType { get; init; }

    /// <summary>
    /// An array of key/value pairs, where the key is the value of the attribute and the count is the number of documents that share the key value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentAttributeValueCountPairs")]
    public IReadOnlyList<DocumentAttributeValueCountPair>? DocumentAttributeValueCountPairs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FacetResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentAttributeKey.ValueEquals(other.DocumentAttributeKey)
            && DocumentAttributeValueType.ValueEquals(other.DocumentAttributeValueType)
            && DocumentAttributeValueCountPairs.ValueEquals(other.DocumentAttributeValueCountPairs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentAttributeKey);
        hash.AddValue(DocumentAttributeValueType);
        hash.AddValue(DocumentAttributeValueCountPairs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
