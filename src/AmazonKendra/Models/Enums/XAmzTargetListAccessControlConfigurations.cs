using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccessControlConfigurations>))]
public sealed class XAmzTargetListAccessControlConfigurations : OpenStringEnum<XAmzTargetListAccessControlConfigurations>
{
    private XAmzTargetListAccessControlConfigurations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccessControlConfigurations AwsKendraFrontendServiceListAccessControlConfigurations = new(
        "AWSKendraFrontendService.ListAccessControlConfigurations");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListAccessControlConfigurations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceListAccessControlConfigurations => onAwsKendraFrontendServiceListAccessControlConfigurations(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListAccessControlConfigurations, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceListAccessControlConfigurations) onAwsKendraFrontendServiceListAccessControlConfigurations();
        else otherwise(Value);
    }
}
