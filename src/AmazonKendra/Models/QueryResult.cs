using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record QueryResult
{
    /// <summary>
    /// The identifier for the search. You also use QueryId to identify the search when using the SubmitFeedback API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryId")]
    public string? QueryId { get; init; }

    /// <summary>
    /// The results of the search.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResultItems")]
    public IReadOnlyList<QueryResultItem>? ResultItems { get; init; }

    /// <summary>
    /// Contains the facet results. A FacetResult contains the counts for each field/attribute key that was specified in the Facets input parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FacetResults")]
    public IReadOnlyList<FacetResult>? FacetResults { get; init; }

    /// <summary>
    /// The total number of items found by the search. However, you can only retrieve up to 100 items. For example, if the search found 192 items, you can only retrieve the first 100 of the items.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNumberOfResults")]
    public int? TotalNumberOfResults { get; init; }

    /// <summary>
    /// A list of warning codes and their messages on problems with your query. Amazon Kendra currently only supports one type of warning, which is a warning on invalid syntax used in the query. For examples of invalid query syntax, see Searching with advanced query syntax.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Warnings")]
    public IReadOnlyList<Warning>? Warnings { get; init; }

    /// <summary>
    /// A list of information related to suggested spell corrections for a query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpellCorrectedQueries")]
    public IReadOnlyList<SpellCorrectedQuery>? SpellCorrectedQueries { get; init; }

    /// <summary>
    /// The list of featured result items. Featured results are displayed at the top of the search results page, placed above all other results for certain queries. If there's an exact match of a query, then certain documents are featured in the search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeaturedResultsItems")]
    public IReadOnlyList<FeaturedResultsItem>? FeaturedResultsItems { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QueryId.ValueEquals(other.QueryId)
            && ResultItems.ValueEquals(other.ResultItems)
            && FacetResults.ValueEquals(other.FacetResults)
            && TotalNumberOfResults.ValueEquals(other.TotalNumberOfResults)
            && Warnings.ValueEquals(other.Warnings)
            && SpellCorrectedQueries.ValueEquals(other.SpellCorrectedQueries)
            && FeaturedResultsItems.ValueEquals(other.FeaturedResultsItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QueryId);
        hash.AddValue(ResultItems);
        hash.AddValue(FacetResults);
        hash.AddValue(TotalNumberOfResults);
        hash.AddValue(Warnings);
        hash.AddValue(SpellCorrectedQueries);
        hash.AddValue(FeaturedResultsItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
