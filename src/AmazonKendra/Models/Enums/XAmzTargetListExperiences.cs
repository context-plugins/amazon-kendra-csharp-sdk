using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListExperiences>))]
public sealed class XAmzTargetListExperiences : OpenStringEnum<XAmzTargetListExperiences>
{
    private XAmzTargetListExperiences(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListExperiences AwsKendraFrontendServiceListExperiences = new(
        "AWSKendraFrontendService.ListExperiences");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListExperiences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceListExperiences => onAwsKendraFrontendServiceListExperiences(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListExperiences, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListExperiences) onAwsKendraFrontendServiceListExperiences();
        else otherwise(Value);
    }
}
