using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateExperience>))]
public sealed class XAmzTargetUpdateExperience : OpenStringEnum<XAmzTargetUpdateExperience>
{
    private XAmzTargetUpdateExperience(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateExperience AwsKendraFrontendServiceUpdateExperience = new(
        "AWSKendraFrontendService.UpdateExperience");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateExperience,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceUpdateExperience => onAwsKendraFrontendServiceUpdateExperience(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateExperience, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceUpdateExperience) onAwsKendraFrontendServiceUpdateExperience();
        else otherwise(Value);
    }
}
