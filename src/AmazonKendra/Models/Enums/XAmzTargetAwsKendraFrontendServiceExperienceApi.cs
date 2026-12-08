using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceExperienceApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceExperienceApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceExperienceApi>
{
    private XAmzTargetAwsKendraFrontendServiceExperienceApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceExperienceApi AwsKendraFrontendServiceCreateExperience = new(
        "AWSKendraFrontendService.CreateExperience");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateExperience,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceCreateExperience => onAwsKendraFrontendServiceCreateExperience(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateExperience, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceCreateExperience) onAwsKendraFrontendServiceCreateExperience();
        else otherwise(Value);
    }
}
