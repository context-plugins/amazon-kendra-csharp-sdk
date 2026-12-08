using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateQuerySuggestionsBlockList>))]
public sealed class XAmzTargetUpdateQuerySuggestionsBlockList : OpenStringEnum<XAmzTargetUpdateQuerySuggestionsBlockList>
{
    private XAmzTargetUpdateQuerySuggestionsBlockList(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateQuerySuggestionsBlockList AwsKendraFrontendServiceUpdateQuerySuggestionsBlockList = new(
        "AWSKendraFrontendService.UpdateQuerySuggestionsBlockList");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateQuerySuggestionsBlockList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceUpdateQuerySuggestionsBlockList => onAwsKendraFrontendServiceUpdateQuerySuggestionsBlockList(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateQuerySuggestionsBlockList, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceUpdateQuerySuggestionsBlockList) onAwsKendraFrontendServiceUpdateQuerySuggestionsBlockList();
        else otherwise(Value);
    }
}
