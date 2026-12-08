using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi>
{
    private XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi AwsKendraFrontendServiceGetQuerySuggestions = new(
        "AWSKendraFrontendService.GetQuerySuggestions");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceGetQuerySuggestions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceGetQuerySuggestions => onAwsKendraFrontendServiceGetQuerySuggestions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceGetQuerySuggestions, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceGetQuerySuggestions) onAwsKendraFrontendServiceGetQuerySuggestions();
        else otherwise(Value);
    }
}
