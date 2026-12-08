using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// The metric you want to retrieve. You can specify only one metric per call. For more information about the metrics you can view, see Gaining insights with search analytics.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricType>))]
public sealed class MetricType : OpenStringEnum<MetricType>
{
    private MetricType(string value) : base(value)
    {
    }

    public static readonly MetricType QueriesByCount = new("QUERIES_BY_COUNT");

    public static readonly MetricType QueriesByZeroClickRate = new("QUERIES_BY_ZERO_CLICK_RATE");

    public static readonly MetricType QueriesByZeroResultRate = new("QUERIES_BY_ZERO_RESULT_RATE");

    public static readonly MetricType DocsByClickCount = new("DOCS_BY_CLICK_COUNT");

    public static readonly MetricType AggQueryDocMetrics = new("AGG_QUERY_DOC_METRICS");

    public static readonly MetricType TrendQueryDocMetrics = new("TREND_QUERY_DOC_METRICS");

    public TResult Match<TResult>(Func<TResult> onQueriesByCount,
        Func<TResult> onQueriesByZeroClickRate,
        Func<TResult> onQueriesByZeroResultRate,
        Func<TResult> onDocsByClickCount,
        Func<TResult> onAggQueryDocMetrics,
        Func<TResult> onTrendQueryDocMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == QueriesByCount => onQueriesByCount(),
            _ when this == QueriesByZeroClickRate => onQueriesByZeroClickRate(),
            _ when this == QueriesByZeroResultRate => onQueriesByZeroResultRate(),
            _ when this == DocsByClickCount => onDocsByClickCount(),
            _ when this == AggQueryDocMetrics => onAggQueryDocMetrics(),
            _ when this == TrendQueryDocMetrics => onTrendQueryDocMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueriesByCount,
        Action onQueriesByZeroClickRate,
        Action onQueriesByZeroResultRate,
        Action onDocsByClickCount,
        Action onAggQueryDocMetrics,
        Action onTrendQueryDocMetrics,
        Action<string> otherwise)
    {
        if (this == QueriesByCount) onQueriesByCount();
        else if (this == QueriesByZeroClickRate) onQueriesByZeroClickRate();
        else if (this == QueriesByZeroResultRate) onQueriesByZeroResultRate();
        else if (this == DocsByClickCount) onDocsByClickCount();
        else if (this == AggQueryDocMetrics) onAggQueryDocMetrics();
        else if (this == TrendQueryDocMetrics) onTrendQueryDocMetrics();
        else otherwise(Value);
    }
}
