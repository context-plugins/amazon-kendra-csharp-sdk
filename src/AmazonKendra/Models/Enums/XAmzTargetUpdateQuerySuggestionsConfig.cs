using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateQuerySuggestionsConfig>))]
public sealed class XAmzTargetUpdateQuerySuggestionsConfig : OpenStringEnum<XAmzTargetUpdateQuerySuggestionsConfig>
{
    private XAmzTargetUpdateQuerySuggestionsConfig(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateQuerySuggestionsConfig AwsKendraFrontendServiceUpdateQuerySuggestionsConfig = new(
        "AWSKendraFrontendService.UpdateQuerySuggestionsConfig");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateQuerySuggestionsConfig,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceUpdateQuerySuggestionsConfig => onAwsKendraFrontendServiceUpdateQuerySuggestionsConfig(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateQuerySuggestionsConfig, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceUpdateQuerySuggestionsConfig) onAwsKendraFrontendServiceUpdateQuerySuggestionsConfig();
        else otherwise(Value);
    }
}
