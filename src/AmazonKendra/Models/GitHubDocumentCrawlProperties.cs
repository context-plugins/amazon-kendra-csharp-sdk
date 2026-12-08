using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record GitHubDocumentCrawlProperties
{
    /// <summary>
    /// TRUE to index all files with a repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlRepositoryDocuments")]
    public bool? CrawlRepositoryDocuments { get; init; }

    /// <summary>
    /// TRUE to index all issues within a repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlIssue")]
    public bool? CrawlIssue { get; init; }

    /// <summary>
    /// TRUE to index all comments on issues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlIssueComment")]
    public bool? CrawlIssueComment { get; init; }

    /// <summary>
    /// TRUE to include all comment attachments for issues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlIssueCommentAttachment")]
    public bool? CrawlIssueCommentAttachment { get; init; }

    /// <summary>
    /// TRUE to index all pull requests within a repository.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlPullRequest")]
    public bool? CrawlPullRequest { get; init; }

    /// <summary>
    /// TRUE to index all comments on pull requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlPullRequestComment")]
    public bool? CrawlPullRequestComment { get; init; }

    /// <summary>
    /// TRUE to include all comment attachments for pull requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlPullRequestCommentAttachment")]
    public bool? CrawlPullRequestCommentAttachment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
