using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record CollapsedResultDetail
{
    [JsonPropertyName("DocumentAttribute")]
    public required DocumentAttribute DocumentAttribute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of results in the collapsed group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpandedResults")]
    public IReadOnlyList<ExpandedResultItem>? ExpandedResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CollapsedResultDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentAttribute.ValueEquals(other.DocumentAttribute)
            && ExpandedResults.ValueEquals(other.ExpandedResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentAttribute);
        hash.AddValue(ExpandedResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
