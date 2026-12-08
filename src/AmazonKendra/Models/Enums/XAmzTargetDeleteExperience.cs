using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteExperience>))]
public sealed class XAmzTargetDeleteExperience : OpenStringEnum<XAmzTargetDeleteExperience>
{
    private XAmzTargetDeleteExperience(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteExperience AwsKendraFrontendServiceDeleteExperience = new(
        "AWSKendraFrontendService.DeleteExperience");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeleteExperience,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDeleteExperience => onAwsKendraFrontendServiceDeleteExperience(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeleteExperience, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDeleteExperience) onAwsKendraFrontendServiceDeleteExperience();
        else otherwise(Value);
    }
}
