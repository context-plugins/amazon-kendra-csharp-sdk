using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociatePersonasToEntities>))]
public sealed class XAmzTargetAssociatePersonasToEntities : OpenStringEnum<XAmzTargetAssociatePersonasToEntities>
{
    private XAmzTargetAssociatePersonasToEntities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociatePersonasToEntities AwsKendraFrontendServiceAssociatePersonasToEntities = new(
        "AWSKendraFrontendService.AssociatePersonasToEntities");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceAssociatePersonasToEntities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceAssociatePersonasToEntities => onAwsKendraFrontendServiceAssociatePersonasToEntities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceAssociatePersonasToEntities, Action<string> otherwise)
    {
        if (this ==
            AwsKendraFrontendServiceAssociatePersonasToEntities) onAwsKendraFrontendServiceAssociatePersonasToEntities();
        else otherwise(Value);
    }
}
