using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRetrieve>))]
public sealed class XAmzTargetRetrieve : OpenStringEnum<XAmzTargetRetrieve>
{
    private XAmzTargetRetrieve(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRetrieve AwsKendraFrontendServiceRetrieve = new(
        "AWSKendraFrontendService.Retrieve");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceRetrieve, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceRetrieve => onAwsKendraFrontendServiceRetrieve(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceRetrieve, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceRetrieve) onAwsKendraFrontendServiceRetrieve();
        else otherwise(Value);
    }
}
