using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record GitHubConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SaaSConfiguration")]
    public SaaSConfiguration? SaaSConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnPremiseConfiguration")]
    public OnPremiseConfiguration? OnPremiseConfiguration { get; init; }

    /// <summary>
    /// The type of GitHub service you want to connect to—GitHub Enterprise Cloud (SaaS) or GitHub Enterprise Server (on premises).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeGitHubConfiguration? Type { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret that contains the key-value pairs required to connect to your GitHub. The secret must contain a JSON structure with the following keys: personalToken—The access token created in GitHub. For more information on creating a token in GitHub, see Using a GitHub data source.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE to use the GitHub change log to determine which documents require updating in the index. Depending on the GitHub change log's size, it may take longer for Amazon Kendra to use the change log than to scan all of your documents in GitHub.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseChangeLog")]
    public bool? UseChangeLog { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubDocumentCrawlProperties")]
    public GitHubDocumentCrawlProperties? GitHubDocumentCrawlProperties { get; init; }

    /// <summary>
    /// A list of names of the specific repositories you want to index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RepositoryFilter")]
    public IReadOnlyList<string>? RepositoryFilter { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain folder names in your GitHub repository or repositories. Folder names that match the patterns are included in the index. Folder names that don't match the patterns are excluded from the index. If a folder matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the folder isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionFolderNamePatterns")]
    public IReadOnlyList<string>? InclusionFolderNamePatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain file types in your GitHub repository or repositories. File types that match the patterns are included in the index. File types that don't match the patterns are excluded from the index. If a file matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionFileTypePatterns")]
    public IReadOnlyList<string>? InclusionFileTypePatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain file names in your GitHub repository or repositories. File names that match the patterns are included in the index. File names that don't match the patterns are excluded from the index. If a file matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionFileNamePatterns")]
    public IReadOnlyList<string>? InclusionFileNamePatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain folder names in your GitHub repository or repositories. Folder names that match the patterns are excluded from the index. Folder names that don't match the patterns are included in the index. If a folder matches both an exclusion and inclusion pattern, the exclusion pattern takes precedence and the folder isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionFolderNamePatterns")]
    public IReadOnlyList<string>? ExclusionFolderNamePatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain file types in your GitHub repository or repositories. File types that match the patterns are excluded from the index. File types that don't match the patterns are included in the index. If a file matches both an exclusion and inclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionFileTypePatterns")]
    public IReadOnlyList<string>? ExclusionFileTypePatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain file names in your GitHub repository or repositories. File names that match the patterns are excluded from the index. File names that don't match the patterns are included in the index. If a file matches both an exclusion and inclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionFileNamePatterns")]
    public IReadOnlyList<string>? ExclusionFileNamePatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map GitHub repository attributes or field names to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubRepositoryConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubRepositoryConfigurationFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of GitHub commits to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubCommitConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubCommitConfigurationFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of GitHub issues to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubIssueDocumentConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubIssueDocumentConfigurationFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of GitHub issue comments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubIssueCommentConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubIssueCommentConfigurationFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of GitHub issue attachments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubIssueAttachmentConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubIssueAttachmentConfigurationFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of GitHub pull request comments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubPullRequestCommentConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubPullRequestCommentConfigurationFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of GitHub pull requests to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubPullRequestDocumentConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubPullRequestDocumentConfigurationFieldMappings { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map attributes or field names of GitHub pull request attachments to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to GitHub fields. For more information, see Mapping data source fields. The GitHub data source field names must exist in your GitHub custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubPullRequestDocumentAttachmentConfigurationFieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? GitHubPullRequestDocumentAttachmentConfigurationFieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GitHubConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SaaSConfiguration.ValueEquals(other.SaaSConfiguration)
            && OnPremiseConfiguration.ValueEquals(other.OnPremiseConfiguration)
            && Type.ValueEquals(other.Type)
            && SecretArn.ValueEquals(other.SecretArn)
            && UseChangeLog.ValueEquals(other.UseChangeLog)
            && GitHubDocumentCrawlProperties.ValueEquals(other.GitHubDocumentCrawlProperties)
            && RepositoryFilter.ValueEquals(other.RepositoryFilter)
            && InclusionFolderNamePatterns.ValueEquals(other.InclusionFolderNamePatterns)
            && InclusionFileTypePatterns.ValueEquals(other.InclusionFileTypePatterns)
            && InclusionFileNamePatterns.ValueEquals(other.InclusionFileNamePatterns)
            && ExclusionFolderNamePatterns.ValueEquals(other.ExclusionFolderNamePatterns)
            && ExclusionFileTypePatterns.ValueEquals(other.ExclusionFileTypePatterns)
            && ExclusionFileNamePatterns.ValueEquals(other.ExclusionFileNamePatterns)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && GitHubRepositoryConfigurationFieldMappings.ValueEquals(other.GitHubRepositoryConfigurationFieldMappings)
            && GitHubCommitConfigurationFieldMappings.ValueEquals(other.GitHubCommitConfigurationFieldMappings)
            && GitHubIssueDocumentConfigurationFieldMappings.ValueEquals(
                other.GitHubIssueDocumentConfigurationFieldMappings)
            && GitHubIssueCommentConfigurationFieldMappings.ValueEquals(
                other.GitHubIssueCommentConfigurationFieldMappings)
            && GitHubIssueAttachmentConfigurationFieldMappings.ValueEquals(
                other.GitHubIssueAttachmentConfigurationFieldMappings)
            && GitHubPullRequestCommentConfigurationFieldMappings.ValueEquals(
                other.GitHubPullRequestCommentConfigurationFieldMappings)
            && GitHubPullRequestDocumentConfigurationFieldMappings.ValueEquals(
                other.GitHubPullRequestDocumentConfigurationFieldMappings)
            && GitHubPullRequestDocumentAttachmentConfigurationFieldMappings.ValueEquals(
                other.GitHubPullRequestDocumentAttachmentConfigurationFieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SaaSConfiguration);
        hash.AddValue(OnPremiseConfiguration);
        hash.AddValue(Type);
        hash.AddValue(SecretArn);
        hash.AddValue(UseChangeLog);
        hash.AddValue(GitHubDocumentCrawlProperties);
        hash.AddValue(RepositoryFilter);
        hash.AddValue(InclusionFolderNamePatterns);
        hash.AddValue(InclusionFileTypePatterns);
        hash.AddValue(InclusionFileNamePatterns);
        hash.AddValue(ExclusionFolderNamePatterns);
        hash.AddValue(ExclusionFileTypePatterns);
        hash.AddValue(ExclusionFileNamePatterns);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(GitHubRepositoryConfigurationFieldMappings);
        hash.AddValue(GitHubCommitConfigurationFieldMappings);
        hash.AddValue(GitHubIssueDocumentConfigurationFieldMappings);
        hash.AddValue(GitHubIssueCommentConfigurationFieldMappings);
        hash.AddValue(GitHubIssueAttachmentConfigurationFieldMappings);
        hash.AddValue(GitHubPullRequestCommentConfigurationFieldMappings);
        hash.AddValue(GitHubPullRequestDocumentConfigurationFieldMappings);
        hash.AddValue(GitHubPullRequestDocumentAttachmentConfigurationFieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
