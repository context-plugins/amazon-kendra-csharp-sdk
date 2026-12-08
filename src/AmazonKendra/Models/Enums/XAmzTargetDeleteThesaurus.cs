using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteThesaurus>))]
public sealed class XAmzTargetDeleteThesaurus : OpenStringEnum<XAmzTargetDeleteThesaurus>
{
    private XAmzTargetDeleteThesaurus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteThesaurus AwsKendraFrontendServiceDeleteThesaurus = new(
        "AWSKendraFrontendService.DeleteThesaurus");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeleteThesaurus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDeleteThesaurus => onAwsKendraFrontendServiceDeleteThesaurus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeleteThesaurus, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDeleteThesaurus) onAwsKendraFrontendServiceDeleteThesaurus();
        else otherwise(Value);
    }
}
