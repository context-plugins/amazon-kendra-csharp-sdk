using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record TableExcerpt
{
    /// <summary>
    /// A list of rows in the table excerpt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Rows")]
    public IReadOnlyList<TableRow>? Rows { get; init; }

    /// <summary>
    /// A count of the number of rows in the original table within the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfRows")]
    public int? TotalNumberOfRows { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TableExcerpt? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rows.ValueEquals(other.Rows)
            && TotalNumberOfRows.ValueEquals(other.TotalNumberOfRows)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rows);
        hash.AddValue(TotalNumberOfRows);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
