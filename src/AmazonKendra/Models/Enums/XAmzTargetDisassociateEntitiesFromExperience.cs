using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisassociateEntitiesFromExperience>))]
public sealed class XAmzTargetDisassociateEntitiesFromExperience : OpenStringEnum<XAmzTargetDisassociateEntitiesFromExperience>
{
    private XAmzTargetDisassociateEntitiesFromExperience(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisassociateEntitiesFromExperience AwsKendraFrontendServiceDisassociateEntitiesFromExperience = new(
        "AWSKendraFrontendService.DisassociateEntitiesFromExperience");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDisassociateEntitiesFromExperience,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceDisassociateEntitiesFromExperience => onAwsKendraFrontendServiceDisassociateEntitiesFromExperience(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDisassociateEntitiesFromExperience, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceDisassociateEntitiesFromExperience) onAwsKendraFrontendServiceDisassociateEntitiesFromExperience();
        else otherwise(Value);
    }
}
