using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDataSource>))]
public sealed class XAmzTargetDescribeDataSource : OpenStringEnum<XAmzTargetDescribeDataSource>
{
    private XAmzTargetDescribeDataSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDataSource AwsKendraFrontendServiceDescribeDataSource = new(
        "AWSKendraFrontendService.DescribeDataSource");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeDataSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDescribeDataSource => onAwsKendraFrontendServiceDescribeDataSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeDataSource, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDescribeDataSource) onAwsKendraFrontendServiceDescribeDataSource();
        else otherwise(Value);
    }
}
