using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteFaq>))]
public sealed class XAmzTargetDeleteFaq : OpenStringEnum<XAmzTargetDeleteFaq>
{
    private XAmzTargetDeleteFaq(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteFaq AwsKendraFrontendServiceDeleteFaq = new(
        "AWSKendraFrontendService.DeleteFaq");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeleteFaq, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDeleteFaq => onAwsKendraFrontendServiceDeleteFaq(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeleteFaq, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDeleteFaq) onAwsKendraFrontendServiceDeleteFaq();
        else otherwise(Value);
    }
}
