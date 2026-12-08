using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DescribePrincipalMappingResponse
{
    /// <summary>
    /// Shows the identifier of the index to see information on the processing of PUT and DELETE actions for mapping users to their groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexId")]
    public string? IndexId { get; init; }

    /// <summary>
    /// Shows the identifier of the data source to see information on the processing of PUT and DELETE actions for mapping users to their groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceId")]
    public string? DataSourceId { get; init; }

    /// <summary>
    /// Shows the identifier of the group to see information on the processing of PUT and DELETE actions for mapping users to their groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// Shows the following information on the processing of PUT and DELETE actions for mapping users to their groups: Status—the status can be either PROCESSING, SUCCEEDED, DELETING, DELETED, or FAILED. Last updated—the last date-time an action was updated. Received—the last date-time an action was received or submitted. Ordering ID—the latest action that should process and apply after other actions. Failure reason—the reason an action could not be processed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupOrderingIdSummaries")]
    public IReadOnlyList<GroupOrderingIdSummary>? GroupOrderingIdSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribePrincipalMappingResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && DataSourceId.ValueEquals(other.DataSourceId)
            && GroupId.ValueEquals(other.GroupId)
            && GroupOrderingIdSummaries.ValueEquals(other.GroupOrderingIdSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(DataSourceId);
        hash.AddValue(GroupId);
        hash.AddValue(GroupOrderingIdSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
