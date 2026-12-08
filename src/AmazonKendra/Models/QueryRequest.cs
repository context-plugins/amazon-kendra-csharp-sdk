using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record QueryRequest
{
    /// <summary>
    /// The identifier of the index for the search.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The input query text for the search. Amazon Kendra truncates queries at 30 token words, which excludes punctuation and stop words. Truncation still applies if you use Boolean or more advanced, complex queries. For example, Timeoff AND October AND Category:HR is counted as 3 tokens: timeoff, october, hr. For more information, see Searching with advanced query syntax in the Amazon Kendra Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryText")]
    public string? QueryText { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeFilter")]
    public AttributeFilter? AttributeFilter { get; init; }

    /// <summary>
    /// An array of documents fields/attributes for faceted search. Amazon Kendra returns a count for each field key specified. This helps your users narrow their search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Facets")]
    public IReadOnlyList<Facet>? Facets { get; init; }

    /// <summary>
    /// An array of document fields/attributes to include in the response. You can limit the response to include certain document fields. By default, all document attributes are included in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedDocumentAttributes")]
    public IReadOnlyList<string>? RequestedDocumentAttributes { get; init; }

    /// <summary>
    /// Sets the type of query result or response. Only results for the specified type are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryResultTypeFilter")]
    public QueryResultTypeFilter? QueryResultTypeFilter { get; init; }

    /// <summary>
    /// Overrides relevance tuning configurations of fields/attributes set at the index level. If you use this API to override the relevance tuning configured at the index level, but there is no relevance tuning configured at the index level, then Amazon Kendra does not apply any relevance tuning. If there is relevance tuning configured for fields at the index level, and you use this API to override only some of these fields, then for the fields you did not override, the importance is set to 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentRelevanceOverrideConfigurations")]
    public IReadOnlyList<DocumentRelevanceConfiguration>? DocumentRelevanceOverrideConfigurations { get; init; }

    /// <summary>
    /// Query results are returned in pages the size of the PageSize parameter. By default, Amazon Kendra returns the first page of results. Use this parameter to get result pages after the first one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageNumber")]
    public int? PageNumber { get; init; }

    /// <summary>
    /// Sets the number of results that are returned in each page of results. The default page size is 10. The maximum number of results returned is 100. If you ask for more than 100 results, only 100 are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PageSize")]
    public int? PageSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortingConfiguration")]
    public SortingConfiguration? SortingConfiguration { get; init; }

    /// <summary>
    /// Provides configuration information to determine how the results of a query are sorted. You can set upto 3 fields that Amazon Kendra should sort the results on, and specify whether the results should be sorted in ascending or descending order. The sort field quota can be increased. If you don't provide a sorting configuration, the results are sorted by the relevance that Amazon Kendra determines for the result. In the case of ties in sorting the results, the results are sorted by relevance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortingConfigurations")]
    public IReadOnlyList<SortingConfiguration>? SortingConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserContext")]
    public UserContext? UserContext { get; init; }

    /// <summary>
    /// Provides an identifier for a specific user. The VisitorId should be a unique identifier, such as a GUID. Don't use personally identifiable information, such as the user's email address, as the VisitorId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VisitorId")]
    public string? VisitorId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpellCorrectionConfiguration")]
    public SpellCorrectionConfiguration? SpellCorrectionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollapseConfiguration")]
    public CollapseConfiguration? CollapseConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && QueryText.ValueEquals(other.QueryText)
            && AttributeFilter.ValueEquals(other.AttributeFilter)
            && Facets.ValueEquals(other.Facets)
            && RequestedDocumentAttributes.ValueEquals(other.RequestedDocumentAttributes)
            && QueryResultTypeFilter.ValueEquals(other.QueryResultTypeFilter)
            && DocumentRelevanceOverrideConfigurations.ValueEquals(other.DocumentRelevanceOverrideConfigurations)
            && PageNumber.ValueEquals(other.PageNumber)
            && PageSize.ValueEquals(other.PageSize)
            && SortingConfiguration.ValueEquals(other.SortingConfiguration)
            && SortingConfigurations.ValueEquals(other.SortingConfigurations)
            && UserContext.ValueEquals(other.UserContext)
            && VisitorId.ValueEquals(other.VisitorId)
            && SpellCorrectionConfiguration.ValueEquals(other.SpellCorrectionConfiguration)
            && CollapseConfiguration.ValueEquals(other.CollapseConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(QueryText);
        hash.AddValue(AttributeFilter);
        hash.AddValue(Facets);
        hash.AddValue(RequestedDocumentAttributes);
        hash.AddValue(QueryResultTypeFilter);
        hash.AddValue(DocumentRelevanceOverrideConfigurations);
        hash.AddValue(PageNumber);
        hash.AddValue(PageSize);
        hash.AddValue(SortingConfiguration);
        hash.AddValue(SortingConfigurations);
        hash.AddValue(UserContext);
        hash.AddValue(VisitorId);
        hash.AddValue(SpellCorrectionConfiguration);
        hash.AddValue(CollapseConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
