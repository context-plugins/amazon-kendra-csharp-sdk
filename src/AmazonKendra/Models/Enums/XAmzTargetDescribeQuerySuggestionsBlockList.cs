using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeQuerySuggestionsBlockList>))]
public sealed class XAmzTargetDescribeQuerySuggestionsBlockList : OpenStringEnum<XAmzTargetDescribeQuerySuggestionsBlockList>
{
    private XAmzTargetDescribeQuerySuggestionsBlockList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeQuerySuggestionsBlockList AwsKendraFrontendServiceDescribeQuerySuggestionsBlockList = new(
        "AWSKendraFrontendService.DescribeQuerySuggestionsBlockList");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeQuerySuggestionsBlockList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDescribeQuerySuggestionsBlockList => onAwsKendraFrontendServiceDescribeQuerySuggestionsBlockList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeQuerySuggestionsBlockList, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDescribeQuerySuggestionsBlockList) onAwsKendraFrontendServiceDescribeQuerySuggestionsBlockList();
        else otherwise(Value);
    }
}
