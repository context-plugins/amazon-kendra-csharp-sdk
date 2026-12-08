using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateThesaurus>))]
public sealed class XAmzTargetUpdateThesaurus : OpenStringEnum<XAmzTargetUpdateThesaurus>
{
    private XAmzTargetUpdateThesaurus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateThesaurus AwsKendraFrontendServiceUpdateThesaurus = new(
        "AWSKendraFrontendService.UpdateThesaurus");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateThesaurus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceUpdateThesaurus => onAwsKendraFrontendServiceUpdateThesaurus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateThesaurus, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceUpdateThesaurus) onAwsKendraFrontendServiceUpdateThesaurus();
        else otherwise(Value);
    }
}
