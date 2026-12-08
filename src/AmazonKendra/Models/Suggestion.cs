using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record Suggestion
{
    /// <summary>
    /// The UUID (universally unique identifier) of a single query suggestion.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public SuggestionValue? Value { get; init; }

    /// <summary>
    /// The list of document IDs and their fields/attributes that are used for a single query suggestion, if document fields set to use for query suggestions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDocuments")]
    public IReadOnlyList<SourceDocument>? SourceDocuments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Suggestion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Value.ValueEquals(other.Value)
            && SourceDocuments.ValueEquals(other.SourceDocuments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Value);
        hash.AddValue(SourceDocuments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
