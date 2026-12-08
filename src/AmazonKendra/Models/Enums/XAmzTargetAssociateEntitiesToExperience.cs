using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateEntitiesToExperience>))]
public sealed class XAmzTargetAssociateEntitiesToExperience : OpenStringEnum<XAmzTargetAssociateEntitiesToExperience>
{
    private XAmzTargetAssociateEntitiesToExperience(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateEntitiesToExperience AwsKendraFrontendServiceAssociateEntitiesToExperience = new(
        "AWSKendraFrontendService.AssociateEntitiesToExperience");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceAssociateEntitiesToExperience,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceAssociateEntitiesToExperience => onAwsKendraFrontendServiceAssociateEntitiesToExperience(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceAssociateEntitiesToExperience, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceAssociateEntitiesToExperience) onAwsKendraFrontendServiceAssociateEntitiesToExperience();
        else otherwise(Value);
    }
}
