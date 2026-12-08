using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceFaqsApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceFaqsApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceFaqsApi>
{
    private XAmzTargetAwsKendraFrontendServiceFaqsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceFaqsApi AwsKendraFrontendServiceCreateFaq = new(
        "AWSKendraFrontendService.CreateFaq");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateFaq, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceCreateFaq => onAwsKendraFrontendServiceCreateFaq(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateFaq, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceCreateFaq) onAwsKendraFrontendServiceCreateFaq();
        else otherwise(Value);
    }
}
