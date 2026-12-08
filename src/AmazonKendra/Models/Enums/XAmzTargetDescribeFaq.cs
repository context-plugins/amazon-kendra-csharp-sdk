using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFaq>))]
public sealed class XAmzTargetDescribeFaq : OpenStringEnum<XAmzTargetDescribeFaq>
{
    private XAmzTargetDescribeFaq(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFaq AwsKendraFrontendServiceDescribeFaq = new(
        "AWSKendraFrontendService.DescribeFaq");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeFaq,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDescribeFaq => onAwsKendraFrontendServiceDescribeFaq(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeFaq, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDescribeFaq) onAwsKendraFrontendServiceDescribeFaq();
        else otherwise(Value);
    }
}
