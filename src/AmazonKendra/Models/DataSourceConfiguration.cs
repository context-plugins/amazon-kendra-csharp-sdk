using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DataSourceConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3Configuration")]
    public S3DataSourceConfiguration? S3Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SharePointConfiguration")]
    public SharePointConfiguration? SharePointConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DatabaseConfiguration")]
    public DatabaseConfiguration? DatabaseConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SalesforceConfiguration")]
    public SalesforceConfiguration? SalesforceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OneDriveConfiguration")]
    public OneDriveConfiguration? OneDriveConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNowConfiguration")]
    public ServiceNowConfiguration? ServiceNowConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConfluenceConfiguration")]
    public ConfluenceConfiguration? ConfluenceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoogleDriveConfiguration")]
    public GoogleDriveConfiguration? GoogleDriveConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCrawlerConfiguration")]
    public WebCrawlerConfiguration? WebCrawlerConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkDocsConfiguration")]
    public WorkDocsConfiguration? WorkDocsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FsxConfiguration")]
    public FsxConfiguration? FsxConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlackConfiguration")]
    public SlackConfiguration? SlackConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BoxConfiguration")]
    public BoxConfiguration? BoxConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuipConfiguration")]
    public QuipConfiguration? QuipConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JiraConfiguration")]
    public JiraConfiguration? JiraConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GitHubConfiguration")]
    public GitHubConfiguration? GitHubConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AlfrescoConfiguration")]
    public AlfrescoConfiguration? AlfrescoConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateConfiguration")]
    public TemplateConfiguration? TemplateConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
