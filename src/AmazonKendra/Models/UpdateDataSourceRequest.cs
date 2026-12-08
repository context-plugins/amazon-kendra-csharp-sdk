using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record UpdateDataSourceRequest
{
    /// <summary>
    /// The identifier of the data source connector you want to update.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A new name for the data source connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The identifier of the index used with the data source connector.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Configuration")]
    public DataSourceConfiguration? Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    /// <summary>
    /// A new description for the data source connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The sync schedule you want to update for the data source connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Schedule")]
    public string? Schedule { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role with permission to access the data source and required resources. For more information, see IAM roles for Amazon Kendra.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The code for a language you want to update for the data source connector. This allows you to support a language for all documents when updating the data source. English is supported by default. For more information on supported languages, including their codes, see Adding documents in languages other than English.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LanguageCode")]
    public string? LanguageCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomDocumentEnrichmentConfiguration")]
    public CustomDocumentEnrichmentConfiguration? CustomDocumentEnrichmentConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
