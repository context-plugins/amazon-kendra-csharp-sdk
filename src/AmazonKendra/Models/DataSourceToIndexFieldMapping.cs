using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DataSourceToIndexFieldMapping
{
    /// <summary>
    /// The name of the field in the data source. You must first create the index field using the UpdateIndex API.
    /// </summary>
    [JsonPropertyName("DataSourceFieldName")]
    public required string DataSourceFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The format for date fields in the data source. If the field specified in DataSourceFieldName is a date field, you must specify the date format. If the field is not a date field, an exception is thrown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateFieldFormat")]
    public string? DateFieldFormat { get; init; }

    /// <summary>
    /// The name of the index field to map to the data source field. The index field type must match the data source field type.
    /// </summary>
    [JsonPropertyName("IndexFieldName")]
    public required string IndexFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
