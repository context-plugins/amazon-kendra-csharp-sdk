using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRescore>))]
public sealed class XAmzTargetRescore : OpenStringEnum<XAmzTargetRescore>
{
    private XAmzTargetRescore(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRescore AwsKendraRerankingFrontendServiceRescore = new(
        "AWSKendraRerankingFrontendService.Rescore");

    public TResult Match<TResult>(Func<TResult> onAwsKendraRerankingFrontendServiceRescore,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraRerankingFrontendServiceRescore => onAwsKendraRerankingFrontendServiceRescore(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraRerankingFrontendServiceRescore, Action<string> otherwise)
    {
        if (this == AwsKendraRerankingFrontendServiceRescore) onAwsKendraRerankingFrontendServiceRescore();
        else otherwise(Value);
    }
}
