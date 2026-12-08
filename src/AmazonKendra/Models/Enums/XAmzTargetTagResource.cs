using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource AwsKendraFrontendServiceTagResource = new(
        "AWSKendraFrontendService.TagResource");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceTagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceTagResource => onAwsKendraFrontendServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceTagResource, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceTagResource) onAwsKendraFrontendServiceTagResource();
        else otherwise(Value);
    }
}
