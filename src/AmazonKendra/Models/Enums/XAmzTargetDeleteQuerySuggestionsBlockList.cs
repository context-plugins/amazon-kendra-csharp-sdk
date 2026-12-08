using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteQuerySuggestionsBlockList>))]
public sealed class XAmzTargetDeleteQuerySuggestionsBlockList : OpenStringEnum<XAmzTargetDeleteQuerySuggestionsBlockList>
{
    private XAmzTargetDeleteQuerySuggestionsBlockList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteQuerySuggestionsBlockList AwsKendraFrontendServiceDeleteQuerySuggestionsBlockList = new(
        "AWSKendraFrontendService.DeleteQuerySuggestionsBlockList");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeleteQuerySuggestionsBlockList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDeleteQuerySuggestionsBlockList => onAwsKendraFrontendServiceDeleteQuerySuggestionsBlockList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeleteQuerySuggestionsBlockList, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDeleteQuerySuggestionsBlockList) onAwsKendraFrontendServiceDeleteQuerySuggestionsBlockList();
        else otherwise(Value);
    }
}
