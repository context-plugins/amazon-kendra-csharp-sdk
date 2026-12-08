using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeQuerySuggestionsConfig>))]
public sealed class XAmzTargetDescribeQuerySuggestionsConfig : OpenStringEnum<XAmzTargetDescribeQuerySuggestionsConfig>
{
    private XAmzTargetDescribeQuerySuggestionsConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeQuerySuggestionsConfig AwsKendraFrontendServiceDescribeQuerySuggestionsConfig = new(
        "AWSKendraFrontendService.DescribeQuerySuggestionsConfig");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeQuerySuggestionsConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDescribeQuerySuggestionsConfig => onAwsKendraFrontendServiceDescribeQuerySuggestionsConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeQuerySuggestionsConfig, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDescribeQuerySuggestionsConfig) onAwsKendraFrontendServiceDescribeQuerySuggestionsConfig();
        else otherwise(Value);
    }
}
