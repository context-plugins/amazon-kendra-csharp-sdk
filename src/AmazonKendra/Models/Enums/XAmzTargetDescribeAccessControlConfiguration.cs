using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAccessControlConfiguration>))]
public sealed class XAmzTargetDescribeAccessControlConfiguration : OpenStringEnum<XAmzTargetDescribeAccessControlConfiguration>
{
    private XAmzTargetDescribeAccessControlConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAccessControlConfiguration AwsKendraFrontendServiceDescribeAccessControlConfiguration = new(
        "AWSKendraFrontendService.DescribeAccessControlConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeAccessControlConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDescribeAccessControlConfiguration => onAwsKendraFrontendServiceDescribeAccessControlConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeAccessControlConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDescribeAccessControlConfiguration) onAwsKendraFrontendServiceDescribeAccessControlConfiguration();
        else otherwise(Value);
    }
}
