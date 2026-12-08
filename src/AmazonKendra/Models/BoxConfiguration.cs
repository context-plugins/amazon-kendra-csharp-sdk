using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record BoxConfiguration
{
    /// <summary>
    /// The identifier of the Box Enterprise platform. You can find the enterprise ID in the Box Developer Console settings or when you create an app in Box and download your authentication credentials. For example, 801234567.
    /// </summary>
    [JsonPropertyName("EnterpriseId")]
    public required string EnterpriseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret that contains the key-value pairs required to connect to your Box platform. The secret must contain a JSON structure with the following keys: clientID—The identifier of the client OAuth 2.0 authentication application created in Box. clientSecret—A set of characters known only to the OAuth 2.0 authentication application created in Box. publicKeyId—The identifier of the public key contained within an identity certificate. privateKey—A set of characters that make up an encryption key. passphrase—A set of characters that act like a passwo
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE to use the Slack change log to determine which documents require updating in the index. Depending on the data source change log's size, it may take longer for Amazon Kendra to use the change log than to scan all of your documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseChangeLog")]
    public bool? UseChangeLog { get; init; }

    /// <summary>
    /// TRUE to index comments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlComments")]
    public bool? CrawlComments { get; init; }

    /// <summary>
    /// TRUE to index the contents of tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlTasks")]
    public bool? CrawlTasks { get; init; }

    /// <summary>
    /// TRUE to index web links.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlWebLinks")]
    public bool? CrawlWebLinks { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Box files to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Box fields. For more information, see Mapping data source fields. The Box field names must exist in your Box custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FileFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Box tasks to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Box fields. For more information, see Mapping data source fields. The Box field names must exist in your Box custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? TaskFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Box comments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Box fields. For more information, see Mapping data source fields. The Box field names must exist in your Box custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommentFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? CommentFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Box web links to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Box fields. For more information, see Mapping data source fields. The Box field names must exist in your Box custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebLinkFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? WebLinkFieldMappings { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain files and folders in your Box platform. Files and folders that match the patterns are included in the index. Files and folders that don't match the patterns are excluded from the index. If a file or folder matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file or folder isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain files and folders from your Box platform. Files and folders that match the patterns are excluded from the index.Files and folders that don't match the patterns are included in the index. If a file or folder matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file or folder isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BoxConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnterpriseId.ValueEquals(other.EnterpriseId)
            && SecretArn.ValueEquals(other.SecretArn)
            && UseChangeLog.ValueEquals(other.UseChangeLog)
            && CrawlComments.ValueEquals(other.CrawlComments)
            && CrawlTasks.ValueEquals(other.CrawlTasks)
            && CrawlWebLinks.ValueEquals(other.CrawlWebLinks)
            && FileFieldMappings.ValueEquals(other.FileFieldMappings)
            && TaskFieldMappings.ValueEquals(other.TaskFieldMappings)
            && CommentFieldMappings.ValueEquals(other.CommentFieldMappings)
            && WebLinkFieldMappings.ValueEquals(other.WebLinkFieldMappings)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnterpriseId);
        hash.AddValue(SecretArn);
        hash.AddValue(UseChangeLog);
        hash.AddValue(CrawlComments);
        hash.AddValue(CrawlTasks);
        hash.AddValue(CrawlWebLinks);
        hash.AddValue(FileFieldMappings);
        hash.AddValue(TaskFieldMappings);
        hash.AddValue(CommentFieldMappings);
        hash.AddValue(WebLinkFieldMappings);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
