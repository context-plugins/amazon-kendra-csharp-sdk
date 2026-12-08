using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget AwsKendraFrontendServiceCreateAccessControlConfiguration = new(
        "AWSKendraFrontendService.CreateAccessControlConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateAccessControlConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceCreateAccessControlConfiguration => onAwsKendraFrontendServiceCreateAccessControlConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateAccessControlConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceCreateAccessControlConfiguration) onAwsKendraFrontendServiceCreateAccessControlConfiguration();
        else otherwise(Value);
    }
}
