using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ServiceNowServiceCatalogConfiguration
{
    /// <summary>
    /// TRUE to index attachments to service catalog items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlAttachments")]
    public bool? CrawlAttachments { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain attachments of catalogs in your ServiceNow. Item that match the patterns are included in the index. Items that don't match the patterns are excluded from the index. If an item matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the item isn't included in the index. The regex is applied to the file name of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAttachmentFilePatterns")]
    public IReadOnlyList<string>? IncludeAttachmentFilePatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain attachments of catalogs in your ServiceNow. Item that match the patterns are excluded from the index. Items that don't match the patterns are included in the index. If an item matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the item isn't included in the index. The regex is applied to the file name of the attachment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeAttachmentFilePatterns")]
    public IReadOnlyList<string>? ExcludeAttachmentFilePatterns { get; init; }

    /// <summary>
    /// The name of the ServiceNow field that is mapped to the index document contents field in the Amazon Kendra index.
    /// </summary>
    [JsonPropertyName("DocumentDataFieldName")]
    public required string DocumentDataFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the ServiceNow field that is mapped to the index document title field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentTitleFieldName")]
    public string? DocumentTitleFieldName { get; init; }

    /// <summary>
    /// Maps attributes or field names of catalogs to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to ServiceNow fields. For more information, see Mapping data source fields. The ServiceNow data source field names must exist in your ServiceNow custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceNowServiceCatalogConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CrawlAttachments.ValueEquals(other.CrawlAttachments)
            && IncludeAttachmentFilePatterns.ValueEquals(other.IncludeAttachmentFilePatterns)
            && ExcludeAttachmentFilePatterns.ValueEquals(other.ExcludeAttachmentFilePatterns)
            && DocumentDataFieldName.ValueEquals(other.DocumentDataFieldName)
            && DocumentTitleFieldName.ValueEquals(other.DocumentTitleFieldName)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CrawlAttachments);
        hash.AddValue(IncludeAttachmentFilePatterns);
        hash.AddValue(ExcludeAttachmentFilePatterns);
        hash.AddValue(DocumentDataFieldName);
        hash.AddValue(DocumentTitleFieldName);
        hash.AddValue(FieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
