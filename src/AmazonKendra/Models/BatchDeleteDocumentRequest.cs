using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record BatchDeleteDocumentRequest
{
    /// <summary>
    /// The identifier of the index that contains the documents to delete.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One or more identifiers for documents to delete from the index.
    /// </summary>
    [JsonPropertyName("DocumentIdList")]
    public required IReadOnlyList<string> DocumentIdList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceSyncJobMetricTarget")]
    public DataSourceSyncJobMetricTarget? DataSourceSyncJobMetricTarget { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BatchDeleteDocumentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && DocumentIdList.ValueEquals(other.DocumentIdList)
            && DataSourceSyncJobMetricTarget.ValueEquals(other.DataSourceSyncJobMetricTarget)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(DocumentIdList);
        hash.AddValue(DataSourceSyncJobMetricTarget);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
