using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record ConfluenceSpaceToIndexFieldMapping
{
    /// <summary>
    /// The name of the field in the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceFieldName")]
    public DataSourceFieldNameConfluenceSpaceToIndexFieldMapping? DataSourceFieldName { get; init; }

    /// <summary>
    /// The format for date fields in the data source. If the field specified in DataSourceFieldName is a date field you must specify the date format. If the field is not a date field, an exception is thrown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateFieldFormat")]
    public string? DateFieldFormat { get; init; }

    /// <summary>
    /// The name of the index field to map to the Confluence data source field. The index field type must match the Confluence field type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexFieldName")]
    public string? IndexFieldName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
