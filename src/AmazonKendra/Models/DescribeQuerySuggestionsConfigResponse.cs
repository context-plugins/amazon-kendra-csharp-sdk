using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record DescribeQuerySuggestionsConfigResponse
{
    /// <summary>
    /// Whether query suggestions are currently in ENABLED mode or LEARN_ONLY mode. By default, Amazon Kendra enables query suggestions.LEARN_ONLY turns off query suggestions for your users. You can change the mode using the UpdateQuerySuggestionsConfig API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Mode")]
    public Mode? Mode { get; init; }

    /// <summary>
    /// Whether the status of query suggestions settings is currently ACTIVE or UPDATING. Active means the current settings apply and Updating means your changed settings are in the process of applying.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusDescribeQuerySuggestionsConfigResponse? Status { get; init; }

    /// <summary>
    /// How recent your queries are in your query log time window (in days).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryLogLookBackWindowInDays")]
    public int? QueryLogLookBackWindowInDays { get; init; }

    /// <summary>
    /// TRUE to use all queries, otherwise use only queries that include user information to generate the query suggestions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeQueriesWithoutUserInformation")]
    public bool? IncludeQueriesWithoutUserInformation { get; init; }

    /// <summary>
    /// The minimum number of unique users who must search a query in order for the query to be eligible to suggest to your users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumNumberOfQueryingUsers")]
    public int? MinimumNumberOfQueryingUsers { get; init; }

    /// <summary>
    /// The minimum number of times a query must be searched in order for the query to be eligible to suggest to your users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumQueryCount")]
    public int? MinimumQueryCount { get; init; }

    /// <summary>
    /// The Unix timestamp when query suggestions for an index was last updated. Amazon Kendra automatically updates suggestions every 24 hours, after you change a setting or after you apply a block list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastSuggestionsBuildTime")]
    public DateTimeOffset? LastSuggestionsBuildTime { get; init; }

    /// <summary>
    /// The Unix timestamp when query suggestions for an index was last cleared. After you clear suggestions, Amazon Kendra learns new suggestions based on new queries added to the query log from the time you cleared suggestions. Amazon Kendra only considers re-occurences of a query from the time you cleared suggestions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastClearTime")]
    public DateTimeOffset? LastClearTime { get; init; }

    /// <summary>
    /// The current total count of query suggestions for an index. This count can change when you update your query suggestions settings, if you filter out certain queries from suggestions using a block list, and as the query log accumulates more queries for Amazon Kendra to learn from. If the count is much lower than you expected, it could be because Amazon Kendra needs more queries in the query history to learn from or your current query suggestions settings are too strict.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalSuggestionsCount")]
    public int? TotalSuggestionsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeSuggestionsConfig")]
    public AttributeSuggestionsDescribeConfig? AttributeSuggestionsConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
