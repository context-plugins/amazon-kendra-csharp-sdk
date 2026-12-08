using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SalesforceStandardObjectAttachmentConfiguration
{
    /// <summary>
    /// The name of the field used for the document title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentTitleFieldName")]
    public string? DocumentTitleFieldName { get; init; }

    /// <summary>
    /// One or more objects that map fields in attachments to Amazon Kendra index fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SalesforceStandardObjectAttachmentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentTitleFieldName.ValueEquals(other.DocumentTitleFieldName)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentTitleFieldName);
        hash.AddValue(FieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
