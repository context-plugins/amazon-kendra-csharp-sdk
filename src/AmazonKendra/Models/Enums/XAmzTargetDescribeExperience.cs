using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeExperience>))]
public sealed class XAmzTargetDescribeExperience : OpenStringEnum<XAmzTargetDescribeExperience>
{
    private XAmzTargetDescribeExperience(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeExperience AwsKendraFrontendServiceDescribeExperience = new(
        "AWSKendraFrontendService.DescribeExperience");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeExperience,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDescribeExperience => onAwsKendraFrontendServiceDescribeExperience(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeExperience, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDescribeExperience) onAwsKendraFrontendServiceDescribeExperience();
        else otherwise(Value);
    }
}
