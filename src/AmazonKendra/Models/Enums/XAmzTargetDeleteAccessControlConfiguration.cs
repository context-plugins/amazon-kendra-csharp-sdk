using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAccessControlConfiguration>))]
public sealed class XAmzTargetDeleteAccessControlConfiguration : OpenStringEnum<XAmzTargetDeleteAccessControlConfiguration>
{
    private XAmzTargetDeleteAccessControlConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAccessControlConfiguration AwsKendraFrontendServiceDeleteAccessControlConfiguration = new(
        "AWSKendraFrontendService.DeleteAccessControlConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeleteAccessControlConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDeleteAccessControlConfiguration => onAwsKendraFrontendServiceDeleteAccessControlConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeleteAccessControlConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDeleteAccessControlConfiguration) onAwsKendraFrontendServiceDeleteAccessControlConfiguration();
        else otherwise(Value);
    }
}
