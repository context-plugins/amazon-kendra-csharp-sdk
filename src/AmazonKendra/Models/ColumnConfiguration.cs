using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ColumnConfiguration
{
    /// <summary>
    /// The column that provides the document's identifier.
    /// </summary>
    [JsonPropertyName("DocumentIdColumnName")]
    public required string DocumentIdColumnName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The column that contains the contents of the document.
    /// </summary>
    [JsonPropertyName("DocumentDataColumnName")]
    public required string DocumentDataColumnName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The column that contains the title of the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentTitleColumnName")]
    public string? DocumentTitleColumnName { get; init; }

    /// <summary>
    /// An array of objects that map database column names to the corresponding fields in an index. You must first create the fields in the index using the UpdateIndex API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    /// <summary>
    /// One to five columns that indicate when a document in the database has changed.
    /// </summary>
    [JsonPropertyName("ChangeDetectingColumns")]
    public required IReadOnlyList<string> ChangeDetectingColumns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ColumnConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentIdColumnName.ValueEquals(other.DocumentIdColumnName)
            && DocumentDataColumnName.ValueEquals(other.DocumentDataColumnName)
            && DocumentTitleColumnName.ValueEquals(other.DocumentTitleColumnName)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && ChangeDetectingColumns.ValueEquals(other.ChangeDetectingColumns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentIdColumnName);
        hash.AddValue(DocumentDataColumnName);
        hash.AddValue(DocumentTitleColumnName);
        hash.AddValue(FieldMappings);
        hash.AddValue(ChangeDetectingColumns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
