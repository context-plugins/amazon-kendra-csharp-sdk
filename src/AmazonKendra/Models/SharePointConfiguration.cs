using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record SharePointConfiguration
{
    /// <summary>
    /// The version of Microsoft SharePoint that you use.
    /// </summary>
    [JsonPropertyName("SharePointVersion")]
    public required SharePointVersion SharePointVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Microsoft SharePoint site URLs for the documents you want to index.
    /// </summary>
    [JsonPropertyName("Urls")]
    public required IReadOnlyList<string> Urls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret that contains the user name and password required to connect to the SharePoint instance. For more information, see Microsoft SharePoint.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE to index document attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlAttachments")]
    public bool? CrawlAttachments { get; init; }

    /// <summary>
    /// TRUE to use the SharePoint change log to determine which documents require updating in the index. Depending on the change log's size, it may take longer for Amazon Kendra to use the change log than to scan all of your documents in SharePoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseChangeLog")]
    public bool? UseChangeLog { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain documents in your SharePoint. Documents that match the patterns are included in the index. Documents that don't match the patterns are excluded from the index. If a document matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the document isn't included in the index. The regex applies to the display URL of the SharePoint document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain documents in your SharePoint. Documents that match the patterns are excluded from the index. Documents that don't match the patterns are included in the index. If a document matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the document isn't included in the index. The regex applies to the display URL of the SharePoint document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map SharePoint data source attributes or field names to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to SharePoint fields. For more information, see Mapping data source fields. The SharePoint data source field names must exist in your SharePoint custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    /// <summary>
    /// The Microsoft SharePoint attribute field that contains the title of the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentTitleFieldName")]
    public string? DocumentTitleFieldName { get; init; }

    /// <summary>
    /// TRUE to disable local groups information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableLocalGroups")]
    public bool? DisableLocalGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SslCertificateS3Path")]
    public S3Path? SslCertificateS3Path { get; init; }

    /// <summary>
    /// Whether you want to connect to SharePoint Online using basic authentication of user name and password, or OAuth authentication of user name, password, client ID, and client secret, or AD App-only authentication of client secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationType")]
    public AuthenticationTypeSharePointConfiguration? AuthenticationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProxyConfiguration")]
    public ProxyConfiguration? ProxyConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SharePointConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SharePointVersion.ValueEquals(other.SharePointVersion)
            && Urls.ValueEquals(other.Urls)
            && SecretArn.ValueEquals(other.SecretArn)
            && CrawlAttachments.ValueEquals(other.CrawlAttachments)
            && UseChangeLog.ValueEquals(other.UseChangeLog)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && DocumentTitleFieldName.ValueEquals(other.DocumentTitleFieldName)
            && DisableLocalGroups.ValueEquals(other.DisableLocalGroups)
            && SslCertificateS3Path.ValueEquals(other.SslCertificateS3Path)
            && AuthenticationType.ValueEquals(other.AuthenticationType)
            && ProxyConfiguration.ValueEquals(other.ProxyConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SharePointVersion);
        hash.AddValue(Urls);
        hash.AddValue(SecretArn);
        hash.AddValue(CrawlAttachments);
        hash.AddValue(UseChangeLog);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(FieldMappings);
        hash.AddValue(DocumentTitleFieldName);
        hash.AddValue(DisableLocalGroups);
        hash.AddValue(SslCertificateS3Path);
        hash.AddValue(AuthenticationType);
        hash.AddValue(ProxyConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
