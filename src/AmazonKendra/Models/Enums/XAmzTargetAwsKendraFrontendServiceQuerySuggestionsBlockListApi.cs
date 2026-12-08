using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi>
{
    private XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi AwsKendraFrontendServiceCreateQuerySuggestionsBlockList = new(
        "AWSKendraFrontendService.CreateQuerySuggestionsBlockList");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateQuerySuggestionsBlockList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceCreateQuerySuggestionsBlockList => onAwsKendraFrontendServiceCreateQuerySuggestionsBlockList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateQuerySuggestionsBlockList, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceCreateQuerySuggestionsBlockList) onAwsKendraFrontendServiceCreateQuerySuggestionsBlockList();
        else otherwise(Value);
    }
}
