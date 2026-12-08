using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record GetSnapshotsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapShotTimeFilter")]
    public TimeRange? SnapShotTimeFilter { get; init; }

    /// <summary>
    /// The column headers for the search metrics data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotsDataHeader")]
    public IReadOnlyList<string>? SnapshotsDataHeader { get; init; }

    /// <summary>
    /// The search metrics data. The data returned depends on the metric type you requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotsData")]
    public IReadOnlyList<IReadOnlyList<string>>? SnapshotsData { get; init; }

    /// <summary>
    /// If the response is truncated, Amazon Kendra returns this token, which you can use in a later request to retrieve the next set of search metrics data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSnapshotsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapShotTimeFilter.ValueEquals(other.SnapShotTimeFilter)
            && SnapshotsDataHeader.ValueEquals(other.SnapshotsDataHeader)
            && SnapshotsData.ValueEquals(other.SnapshotsData)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapShotTimeFilter);
        hash.AddValue(SnapshotsDataHeader);
        hash.AddValue(SnapshotsData);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
