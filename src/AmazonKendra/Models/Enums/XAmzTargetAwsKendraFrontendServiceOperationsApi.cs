using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceOperationsApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceOperationsApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceOperationsApi>
{
    private XAmzTargetAwsKendraFrontendServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceOperationsApi AwsKendraFrontendServiceClearQuerySuggestions = new(
        "AWSKendraFrontendService.ClearQuerySuggestions");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceClearQuerySuggestions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceClearQuerySuggestions => onAwsKendraFrontendServiceClearQuerySuggestions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceClearQuerySuggestions, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceClearQuerySuggestions) onAwsKendraFrontendServiceClearQuerySuggestions();
        else otherwise(Value);
    }
}
