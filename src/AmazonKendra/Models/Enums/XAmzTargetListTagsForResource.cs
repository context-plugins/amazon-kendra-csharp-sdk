using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource AwsKendraFrontendServiceListTagsForResource = new(
        "AWSKendraFrontendService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceListTagsForResource => onAwsKendraFrontendServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListTagsForResource, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListTagsForResource) onAwsKendraFrontendServiceListTagsForResource();
        else otherwise(Value);
    }
}
