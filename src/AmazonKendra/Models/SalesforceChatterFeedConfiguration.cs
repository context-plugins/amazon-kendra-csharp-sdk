using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record SalesforceChatterFeedConfiguration
{
    /// <summary>
    /// The name of the column in the Salesforce FeedItem table that contains the content to index. Typically this is the Body column.
    /// </summary>
    [JsonPropertyName("DocumentDataFieldName")]
    public required string DocumentDataFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the column in the Salesforce FeedItem table that contains the title of the document. This is typically the Title column.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentTitleFieldName")]
    public string? DocumentTitleFieldName { get; init; }

    /// <summary>
    /// Maps fields from a Salesforce chatter feed into Amazon Kendra index fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    /// <summary>
    /// Filters the documents in the feed based on status of the user. When you specify ACTIVE_USERS only documents from users who have an active account are indexed. When you specify STANDARD_USER only documents for Salesforce standard users are documented. You can specify both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeFilterTypes")]
    public IReadOnlyList<IncludeFilterType>? IncludeFilterTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SalesforceChatterFeedConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentDataFieldName.ValueEquals(other.DocumentDataFieldName)
            && DocumentTitleFieldName.ValueEquals(other.DocumentTitleFieldName)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && IncludeFilterTypes.ValueEquals(other.IncludeFilterTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentDataFieldName);
        hash.AddValue(DocumentTitleFieldName);
        hash.AddValue(FieldMappings);
        hash.AddValue(IncludeFilterTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
