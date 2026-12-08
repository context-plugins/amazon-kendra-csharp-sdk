using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record AlfrescoConfiguration
{
    /// <summary>
    /// The URL of the Alfresco site. For example, https://hostname:8080.
    /// </summary>
    [JsonPropertyName("SiteUrl")]
    public required string SiteUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Alfresco site. For example, my-site.
    /// </summary>
    [JsonPropertyName("SiteId")]
    public required string SiteId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret that contains the key-value pairs required to connect to your Alfresco data source. The secret must contain a JSON structure with the following keys: username—The user name of the Alfresco account. password—The password of the Alfresco account.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("SslCertificateS3Path")]
    public required S3Path SslCertificateS3Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE to index shared files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlSystemFolders")]
    public bool? CrawlSystemFolders { get; init; }

    /// <summary>
    /// TRUE to index comments of blogs and other content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlComments")]
    public bool? CrawlComments { get; init; }

    /// <summary>
    /// Specify whether to index document libraries, wikis, or blogs. You can specify one or more of these options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityFilter")]
    public IReadOnlyList<EntityFilter>? EntityFilter { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Alfresco document libraries to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Alfresco fields. For more information, see Mapping data source fields. The Alfresco data source field names must exist in your Alfresco custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentLibraryFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? DocumentLibraryFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Alfresco blogs to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Alfresco fields. For more information, see Mapping data source fields. The Alfresco data source field names must exist in your Alfresco custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlogFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? BlogFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Alfresco wikis to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Alfresco fields. For more information, see Mapping data source fields. The Alfresco data source field names must exist in your Alfresco custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WikiFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? WikiFieldMappings { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain files in your Alfresco data source. Files that match the patterns are included in the index. Files that don't match the patterns are excluded from the index. If a file matches both an inclusion pattern and an exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain files in your Alfresco data source. Files that match the patterns are excluded from the index. Files that don't match the patterns are included in the index. If a file matches both an inclusion pattern and an exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AlfrescoConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SiteUrl.ValueEquals(other.SiteUrl)
            && SiteId.ValueEquals(other.SiteId)
            && SecretArn.ValueEquals(other.SecretArn)
            && SslCertificateS3Path.ValueEquals(other.SslCertificateS3Path)
            && CrawlSystemFolders.ValueEquals(other.CrawlSystemFolders)
            && CrawlComments.ValueEquals(other.CrawlComments)
            && EntityFilter.ValueEquals(other.EntityFilter)
            && DocumentLibraryFieldMappings.ValueEquals(other.DocumentLibraryFieldMappings)
            && BlogFieldMappings.ValueEquals(other.BlogFieldMappings)
            && WikiFieldMappings.ValueEquals(other.WikiFieldMappings)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SiteUrl);
        hash.AddValue(SiteId);
        hash.AddValue(SecretArn);
        hash.AddValue(SslCertificateS3Path);
        hash.AddValue(CrawlSystemFolders);
        hash.AddValue(CrawlComments);
        hash.AddValue(EntityFilter);
        hash.AddValue(DocumentLibraryFieldMappings);
        hash.AddValue(BlogFieldMappings);
        hash.AddValue(WikiFieldMappings);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
