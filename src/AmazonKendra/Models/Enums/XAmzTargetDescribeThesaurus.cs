using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeThesaurus>))]
public sealed class XAmzTargetDescribeThesaurus : OpenStringEnum<XAmzTargetDescribeThesaurus>
{
    private XAmzTargetDescribeThesaurus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeThesaurus AwsKendraFrontendServiceDescribeThesaurus = new(
        "AWSKendraFrontendService.DescribeThesaurus");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDescribeThesaurus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDescribeThesaurus => onAwsKendraFrontendServiceDescribeThesaurus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDescribeThesaurus, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDescribeThesaurus) onAwsKendraFrontendServiceDescribeThesaurus();
        else otherwise(Value);
    }
}
