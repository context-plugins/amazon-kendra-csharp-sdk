using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociatePersonasFromEntities>))]
public sealed class XAmzTargetDisassociatePersonasFromEntities : OpenStringEnum<XAmzTargetDisassociatePersonasFromEntities>
{
    private XAmzTargetDisassociatePersonasFromEntities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociatePersonasFromEntities AwsKendraFrontendServiceDisassociatePersonasFromEntities = new(
        "AWSKendraFrontendService.DisassociatePersonasFromEntities");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDisassociatePersonasFromEntities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDisassociatePersonasFromEntities => onAwsKendraFrontendServiceDisassociatePersonasFromEntities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDisassociatePersonasFromEntities, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDisassociatePersonasFromEntities) onAwsKendraFrontendServiceDisassociatePersonasFromEntities();
        else otherwise(Value);
    }
}
