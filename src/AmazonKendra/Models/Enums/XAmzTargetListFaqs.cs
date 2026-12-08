using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFaqs>))]
public sealed class XAmzTargetListFaqs : OpenStringEnum<XAmzTargetListFaqs>
{
    private XAmzTargetListFaqs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFaqs AwsKendraFrontendServiceListFaqs = new(
        "AWSKendraFrontendService.ListFaqs");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListFaqs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceListFaqs => onAwsKendraFrontendServiceListFaqs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListFaqs, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListFaqs) onAwsKendraFrontendServiceListFaqs();
        else otherwise(Value);
    }
}
