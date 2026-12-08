using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record QuipConfiguration
{
    /// <summary>
    /// The Quip site domain. For example, https://quip-company.quipdomain.com/browse. The domain in this example is "quipdomain".
    /// </summary>
    [JsonPropertyName("Domain")]
    public required string Domain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret that contains the key-value pairs that are required to connect to your Quip. The secret must contain a JSON structure with the following keys: accessToken—The token created in Quip. For more information, see Using a Quip data source.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE to index file comments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlFileComments")]
    public bool? CrawlFileComments { get; init; }

    /// <summary>
    /// TRUE to index the contents of chat rooms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlChatRooms")]
    public bool? CrawlChatRooms { get; init; }

    /// <summary>
    /// TRUE to index attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlAttachments")]
    public bool? CrawlAttachments { get; init; }

    /// <summary>
    /// The identifiers of the Quip folders you want to index. You can find the folder ID in your browser URL when you access your folder in Quip. For example, https://quip-company.quipdomain.com/zlLuOVNSarTL/folder-name. The folder ID in this example is "zlLuOVNSarTL".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FolderIds")]
    public IReadOnlyList<string>? FolderIds { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Quip threads to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Quip fields. For more information, see Mapping data source fields. The Quip field names must exist in your Quip custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThreadFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? ThreadFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Quip messages to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Quip fields. For more information, see Mapping data source fields. The Quip field names must exist in your Quip custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MessageFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? MessageFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Quip attachments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Quip fields. For more information, see Mapping data source fields. The Quip field names must exist in your Quip custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? AttachmentFieldMappings { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain files in your Quip file system. Files that match the patterns are included in the index. Files that don't match the patterns are excluded from the index. If a file matches both an inclusion pattern and an exclusion pattern, the exclusion pattern takes precedence, and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain files in your Quip file system. Files that match the patterns are excluded from the index. Files that don’t match the patterns are included in the index. If a file matches both an inclusion pattern and an exclusion pattern, the exclusion pattern takes precedence, and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QuipConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Domain.ValueEquals(other.Domain)
            && SecretArn.ValueEquals(other.SecretArn)
            && CrawlFileComments.ValueEquals(other.CrawlFileComments)
            && CrawlChatRooms.ValueEquals(other.CrawlChatRooms)
            && CrawlAttachments.ValueEquals(other.CrawlAttachments)
            && FolderIds.ValueEquals(other.FolderIds)
            && ThreadFieldMappings.ValueEquals(other.ThreadFieldMappings)
            && MessageFieldMappings.ValueEquals(other.MessageFieldMappings)
            && AttachmentFieldMappings.ValueEquals(other.AttachmentFieldMappings)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Domain);
        hash.AddValue(SecretArn);
        hash.AddValue(CrawlFileComments);
        hash.AddValue(CrawlChatRooms);
        hash.AddValue(CrawlAttachments);
        hash.AddValue(FolderIds);
        hash.AddValue(ThreadFieldMappings);
        hash.AddValue(MessageFieldMappings);
        hash.AddValue(AttachmentFieldMappings);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
