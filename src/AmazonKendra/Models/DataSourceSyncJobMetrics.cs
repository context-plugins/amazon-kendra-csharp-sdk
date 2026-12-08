using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DataSourceSyncJobMetrics
{
    /// <summary>
    /// The number of documents added from the data source up to now in the data source sync.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentsAdded")]
    public string? DocumentsAdded { get; init; }

    /// <summary>
    /// The number of documents modified in the data source up to now in the data source sync run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentsModified")]
    public string? DocumentsModified { get; init; }

    /// <summary>
    /// The number of documents deleted from the data source up to now in the data source sync run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentsDeleted")]
    public string? DocumentsDeleted { get; init; }

    /// <summary>
    /// The number of documents that failed to sync from the data source up to now in the data source sync run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentsFailed")]
    public string? DocumentsFailed { get; init; }

    /// <summary>
    /// The current number of documents crawled by the current sync job in the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentsScanned")]
    public string? DocumentsScanned { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
