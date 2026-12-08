using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceThesaurusApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceThesaurusApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceThesaurusApi>
{
    private XAmzTargetAwsKendraFrontendServiceThesaurusApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceThesaurusApi AwsKendraFrontendServiceCreateThesaurus = new(
        "AWSKendraFrontendService.CreateThesaurus");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateThesaurus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceCreateThesaurus => onAwsKendraFrontendServiceCreateThesaurus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateThesaurus, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceCreateThesaurus) onAwsKendraFrontendServiceCreateThesaurus();
        else otherwise(Value);
    }
}
