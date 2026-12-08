using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SalesforceStandardKnowledgeArticleTypeConfiguration
{
    /// <summary>
    /// The name of the field that contains the document data to index.
    /// </summary>
    [JsonPropertyName("DocumentDataFieldName")]
    public required string DocumentDataFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the field that contains the document title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentTitleFieldName")]
    public string? DocumentTitleFieldName { get; init; }

    /// <summary>
    /// Maps attributes or field names of the knowledge article to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Salesforce fields. For more information, see Mapping data source fields. The Salesforce data source field names must exist in your Salesforce custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SalesforceStandardKnowledgeArticleTypeConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentDataFieldName.ValueEquals(other.DocumentDataFieldName)
            && DocumentTitleFieldName.ValueEquals(other.DocumentTitleFieldName)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentDataFieldName);
        hash.AddValue(DocumentTitleFieldName);
        hash.AddValue(FieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
