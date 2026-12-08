using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record JiraConfiguration
{
    /// <summary>
    /// The URL of the Jira account. For example, company.atlassian.net.
    /// </summary>
    [JsonPropertyName("JiraAccountUrl")]
    public required string JiraAccountUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of a secret in Secrets Manager contains the key-value pairs required to connect to your Jira data source. The secret must contain a JSON structure with the following keys: jiraId—The Jira user name or email. jiraCredentials—The Jira API token. For more information, see Using a Jira data source.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE to use the Jira change log to determine which documents require updating in the index. Depending on the change log's size, it may take longer for Amazon Kendra to use the change log than to scan all of your documents in Jira.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseChangeLog")]
    public bool? UseChangeLog { get; init; }

    /// <summary>
    /// Specify which projects to crawl in your Jira data source. You can specify one or more Jira project IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Project")]
    public IReadOnlyList<string>? Project { get; init; }

    /// <summary>
    /// Specify which issue types to crawl in your Jira data source. You can specify one or more of these options to crawl.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IssueType")]
    public IReadOnlyList<string>? IssueType { get; init; }

    /// <summary>
    /// Specify which statuses to crawl in your Jira data source. You can specify one or more of these options to crawl.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public IReadOnlyList<string>? Status { get; init; }

    /// <summary>
    /// Specify whether to crawl comments, attachments, and work logs. You can specify one or more of these options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IssueSubEntityFilter")]
    public IReadOnlyList<IssueSubEntityFilter>? IssueSubEntityFilter { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Jira attachments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Jira fields. For more information, see Mapping data source fields. The Jira data source field names must exist in your Jira custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? AttachmentFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Jira comments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Jira fields. For more information, see Mapping data source fields. The Jira data source field names must exist in your Jira custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CommentFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? CommentFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Jira issues to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Jira fields. For more information, see Mapping data source fields. The Jira data source field names must exist in your Jira custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IssueFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? IssueFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Jira projects to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Jira fields. For more information, see Mapping data source fields. The Jira data source field names must exist in your Jira custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProjectFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? ProjectFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of Jira work logs to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Jira fields. For more information, see Mapping data source fields. The Jira data source field names must exist in your Jira custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkLogFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? WorkLogFieldMappings { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain file paths, file names, and file types in your Jira data source. Files that match the patterns are included in the index. Files that don't match the patterns are excluded from the index. If a file matches both an inclusion pattern and an exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain file paths, file names, and file types in your Jira data source. Files that match the patterns are excluded from the index. Files that don’t match the patterns are included in the index. If a file matches both an inclusion pattern and an exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JiraConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return JiraAccountUrl.ValueEquals(other.JiraAccountUrl)
            && SecretArn.ValueEquals(other.SecretArn)
            && UseChangeLog.ValueEquals(other.UseChangeLog)
            && Project.ValueEquals(other.Project)
            && IssueType.ValueEquals(other.IssueType)
            && Status.ValueEquals(other.Status)
            && IssueSubEntityFilter.ValueEquals(other.IssueSubEntityFilter)
            && AttachmentFieldMappings.ValueEquals(other.AttachmentFieldMappings)
            && CommentFieldMappings.ValueEquals(other.CommentFieldMappings)
            && IssueFieldMappings.ValueEquals(other.IssueFieldMappings)
            && ProjectFieldMappings.ValueEquals(other.ProjectFieldMappings)
            && WorkLogFieldMappings.ValueEquals(other.WorkLogFieldMappings)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(JiraAccountUrl);
        hash.AddValue(SecretArn);
        hash.AddValue(UseChangeLog);
        hash.AddValue(Project);
        hash.AddValue(IssueType);
        hash.AddValue(Status);
        hash.AddValue(IssueSubEntityFilter);
        hash.AddValue(AttachmentFieldMappings);
        hash.AddValue(CommentFieldMappings);
        hash.AddValue(IssueFieldMappings);
        hash.AddValue(ProjectFieldMappings);
        hash.AddValue(WorkLogFieldMappings);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
