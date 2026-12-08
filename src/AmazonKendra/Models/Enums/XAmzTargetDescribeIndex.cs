using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeIndex>))]
public sealed class XAmzTargetDescribeIndex : OpenStringEnum<XAmzTargetDescribeIndex>
{
    private XAmzTargetDescribeIndex(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeIndex AwsKendraFrontendServiceDescribeIndex = new(
        "AWSKendraFrontendService.DescribeIndex");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeIndex,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDescribeIndex => onAwsKendraFrontendServiceDescribeIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeIndex, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDescribeIndex) onAwsKendraFrontendServiceDescribeIndex();
        else otherwise(Value);
    }
}
