using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateIndex>))]
public sealed class XAmzTargetUpdateIndex : OpenStringEnum<XAmzTargetUpdateIndex>
{
    private XAmzTargetUpdateIndex(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateIndex AwsKendraFrontendServiceUpdateIndex = new(
        "AWSKendraFrontendService.UpdateIndex");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateIndex,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceUpdateIndex => onAwsKendraFrontendServiceUpdateIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateIndex, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceUpdateIndex) onAwsKendraFrontendServiceUpdateIndex();
        else otherwise(Value);
    }
}
