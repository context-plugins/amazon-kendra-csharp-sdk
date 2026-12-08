using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribePrincipalMapping>))]
public sealed class XAmzTargetDescribePrincipalMapping : OpenStringEnum<XAmzTargetDescribePrincipalMapping>
{
    private XAmzTargetDescribePrincipalMapping(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribePrincipalMapping AwsKendraFrontendServiceDescribePrincipalMapping = new(
        "AWSKendraFrontendService.DescribePrincipalMapping");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribePrincipalMapping,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDescribePrincipalMapping => onAwsKendraFrontendServiceDescribePrincipalMapping(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribePrincipalMapping, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDescribePrincipalMapping) onAwsKendraFrontendServiceDescribePrincipalMapping();
        else otherwise(Value);
    }
}
