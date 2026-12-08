using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutPrincipalMapping>))]
public sealed class XAmzTargetPutPrincipalMapping : OpenStringEnum<XAmzTargetPutPrincipalMapping>
{
    private XAmzTargetPutPrincipalMapping(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutPrincipalMapping AwsKendraFrontendServicePutPrincipalMapping = new(
        "AWSKendraFrontendService.PutPrincipalMapping");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServicePutPrincipalMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServicePutPrincipalMapping => onAwsKendraFrontendServicePutPrincipalMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServicePutPrincipalMapping, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServicePutPrincipalMapping) onAwsKendraFrontendServicePutPrincipalMapping();
        else otherwise(Value);
    }
}
