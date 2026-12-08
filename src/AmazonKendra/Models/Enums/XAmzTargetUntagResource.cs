using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource AwsKendraFrontendServiceUntagResource = new(
        "AWSKendraFrontendService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceUntagResource => onAwsKendraFrontendServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUntagResource, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceUntagResource) onAwsKendraFrontendServiceUntagResource();
        else otherwise(Value);
    }
}
