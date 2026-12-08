using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListExperienceEntities>))]
public sealed class XAmzTargetListExperienceEntities : OpenStringEnum<XAmzTargetListExperienceEntities>
{
    private XAmzTargetListExperienceEntities(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListExperienceEntities AwsKendraFrontendServiceListExperienceEntities = new(
        "AWSKendraFrontendService.ListExperienceEntities");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListExperienceEntities,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraFrontendServiceListExperienceEntities => onAwsKendraFrontendServiceListExperienceEntities(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListExperienceEntities, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListExperienceEntities) onAwsKendraFrontendServiceListExperienceEntities();
        else otherwise(Value);
    }
}
