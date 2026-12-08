using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAccessControlConfiguration>))]
public sealed class XAmzTargetUpdateAccessControlConfiguration : OpenStringEnum<XAmzTargetUpdateAccessControlConfiguration>
{
    private XAmzTargetUpdateAccessControlConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAccessControlConfiguration AwsKendraFrontendServiceUpdateAccessControlConfiguration = new(
        "AWSKendraFrontendService.UpdateAccessControlConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateAccessControlConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceUpdateAccessControlConfiguration => onAwsKendraFrontendServiceUpdateAccessControlConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateAccessControlConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceUpdateAccessControlConfiguration) onAwsKendraFrontendServiceUpdateAccessControlConfiguration();
        else otherwise(Value);
    }
}
