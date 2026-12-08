using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SalesforceConfiguration
{
    /// <summary>
    /// The instance URL for the Salesforce site that you want to index.
    /// </summary>
    [JsonPropertyName("ServerUrl")]
    public required string ServerUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Managersecret that contains the key/value pairs required to connect to your Salesforce instance. The secret must contain a JSON structure with the following keys: authenticationUrl - The OAUTH endpoint that Amazon Kendra connects to get an OAUTH token. consumerKey - The application public key generated when you created your Salesforce application. consumerSecret - The application private key generated when you created your Salesforce application. password - The password associated with the user logging in to the Salesforce instance. securityToken -
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Configuration of the Salesforce standard objects that Amazon Kendra indexes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StandardObjectConfigurations")]
    public IReadOnlyList<SalesforceStandardObjectConfiguration>? StandardObjectConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KnowledgeArticleConfiguration")]
    public SalesforceKnowledgeArticleConfiguration? KnowledgeArticleConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChatterFeedConfiguration")]
    public SalesforceChatterFeedConfiguration? ChatterFeedConfiguration { get; init; }

    /// <summary>
    /// Indicates whether Amazon Kendra should index attachments to Salesforce objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlAttachments")]
    public bool? CrawlAttachments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StandardObjectAttachmentConfiguration")]
    public SalesforceStandardObjectAttachmentConfiguration? StandardObjectAttachmentConfiguration { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain documents in your Salesforce. Documents that match the patterns are included in the index. Documents that don't match the patterns are excluded from the index. If a document matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the document isn't included in the index. The pattern is applied to the name of the attached file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAttachmentFilePatterns")]
    public IReadOnlyList<string>? IncludeAttachmentFilePatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain documents in your Salesforce. Documents that match the patterns are excluded from the index. Documents that don't match the patterns are included in the index. If a document matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the document isn't included in the index. The pattern is applied to the name of the attached file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeAttachmentFilePatterns")]
    public IReadOnlyList<string>? ExcludeAttachmentFilePatterns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SalesforceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerUrl.ValueEquals(other.ServerUrl)
            && SecretArn.ValueEquals(other.SecretArn)
            && StandardObjectConfigurations.ValueEquals(other.StandardObjectConfigurations)
            && KnowledgeArticleConfiguration.ValueEquals(other.KnowledgeArticleConfiguration)
            && ChatterFeedConfiguration.ValueEquals(other.ChatterFeedConfiguration)
            && CrawlAttachments.ValueEquals(other.CrawlAttachments)
            && StandardObjectAttachmentConfiguration.ValueEquals(other.StandardObjectAttachmentConfiguration)
            && IncludeAttachmentFilePatterns.ValueEquals(other.IncludeAttachmentFilePatterns)
            && ExcludeAttachmentFilePatterns.ValueEquals(other.ExcludeAttachmentFilePatterns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerUrl);
        hash.AddValue(SecretArn);
        hash.AddValue(StandardObjectConfigurations);
        hash.AddValue(KnowledgeArticleConfiguration);
        hash.AddValue(ChatterFeedConfiguration);
        hash.AddValue(CrawlAttachments);
        hash.AddValue(StandardObjectAttachmentConfiguration);
        hash.AddValue(IncludeAttachmentFilePatterns);
        hash.AddValue(ExcludeAttachmentFilePatterns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
