using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServicePrincipalMappingApi>))]
public sealed class XAmzTargetAwsKendraFrontendServicePrincipalMappingApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServicePrincipalMappingApi>
{
    private XAmzTargetAwsKendraFrontendServicePrincipalMappingApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServicePrincipalMappingApi AwsKendraFrontendServiceDeletePrincipalMapping = new(
        "AWSKendraFrontendService.DeletePrincipalMapping");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeletePrincipalMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDeletePrincipalMapping => onAwsKendraFrontendServiceDeletePrincipalMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeletePrincipalMapping, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDeletePrincipalMapping) onAwsKendraFrontendServiceDeletePrincipalMapping();
        else otherwise(Value);
    }
}
