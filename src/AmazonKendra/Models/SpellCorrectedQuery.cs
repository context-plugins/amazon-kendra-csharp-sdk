using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SpellCorrectedQuery
{
    /// <summary>
    /// The query with the suggested spell corrections.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuggestedQueryText")]
    public string? SuggestedQueryText { get; init; }

    /// <summary>
    /// The corrected misspelled word or words in a query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Corrections")]
    public IReadOnlyList<Correction>? Corrections { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpellCorrectedQuery? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuggestedQueryText.ValueEquals(other.SuggestedQueryText)
            && Corrections.ValueEquals(other.Corrections)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuggestedQueryText);
        hash.AddValue(Corrections);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
