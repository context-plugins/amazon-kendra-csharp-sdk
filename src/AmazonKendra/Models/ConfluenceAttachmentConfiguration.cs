using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ConfluenceAttachmentConfiguration
{
    /// <summary>
    /// TRUE to index attachments of pages and blogs in Confluence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlAttachments")]
    public bool? CrawlAttachments { get; init; }

    /// <summary>
    /// Maps attributes or field names of Confluence attachments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Confluence fields. For more information, see Mapping data source fields. The Confluence data source field names must exist in your Confluence custom metadata. If you specify the AttachentFieldMappings parameter, you must specify at least one field mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentFieldMappings")]
    public IReadOnlyList<ConfluenceAttachmentToIndexFieldMapping>? AttachmentFieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfluenceAttachmentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CrawlAttachments.ValueEquals(other.CrawlAttachments)
            && AttachmentFieldMappings.ValueEquals(other.AttachmentFieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CrawlAttachments);
        hash.AddValue(AttachmentFieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
