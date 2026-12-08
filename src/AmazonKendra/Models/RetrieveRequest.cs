using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record RetrieveRequest
{
    /// <summary>
    /// The identifier of the index to retrieve relevant passages for the search.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The input query text to retrieve relevant passages for the search. Amazon Kendra truncates queries at 30 token words, which excludes punctuation and stop words. Truncation still applies if you use Boolean or more advanced, complex queries. For example, Timeoff AND October AND Category:HR is counted as 3 tokens: timeoff, october, hr. For more information, see Searching with advanced query syntax in the Amazon Kendra Developer Guide.
    /// </summary>
    [JsonPropertyName("QueryText")]
    public required string QueryText
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeFilter")]
    public AttributeFilter? AttributeFilter { get; init; }

    /// <summary>
    /// A list of document fields/attributes to include in the response. You can limit the response to include certain document fields. By default, all document fields are included in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedDocumentAttributes")]
    public IReadOnlyList<string>? RequestedDocumentAttributes { get; init; }

    /// <summary>
    /// Overrides relevance tuning configurations of fields/attributes set at the index level. If you use this API to override the relevance tuning configured at the index level, but there is no relevance tuning configured at the index level, then Amazon Kendra does not apply any relevance tuning. If there is relevance tuning configured for fields at the index level, and you use this API to override only some of these fields, then for the fields you did not override, the importance is set to 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentRelevanceOverrideConfigurations")]
    public IReadOnlyList<DocumentRelevanceConfiguration>? DocumentRelevanceOverrideConfigurations { get; init; }

    /// <summary>
    /// Retrieved relevant passages are returned in pages the size of the PageSize parameter. By default, Amazon Kendra returns the first page of results. Use this parameter to get result pages after the first one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageNumber")]
    public int? PageNumber { get; init; }

    /// <summary>
    /// Sets the number of retrieved relevant passages that are returned in each page of results. The default page size is 10. The maximum number of results returned is 100. If you ask for more than 100 results, only 100 are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageSize")]
    public int? PageSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserContext")]
    public UserContext? UserContext { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RetrieveRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && QueryText.ValueEquals(other.QueryText)
            && AttributeFilter.ValueEquals(other.AttributeFilter)
            && RequestedDocumentAttributes.ValueEquals(other.RequestedDocumentAttributes)
            && DocumentRelevanceOverrideConfigurations.ValueEquals(other.DocumentRelevanceOverrideConfigurations)
            && PageNumber.ValueEquals(other.PageNumber)
            && PageSize.ValueEquals(other.PageSize)
            && UserContext.ValueEquals(other.UserContext)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(QueryText);
        hash.AddValue(AttributeFilter);
        hash.AddValue(RequestedDocumentAttributes);
        hash.AddValue(DocumentRelevanceOverrideConfigurations);
        hash.AddValue(PageNumber);
        hash.AddValue(PageSize);
        hash.AddValue(UserContext);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
