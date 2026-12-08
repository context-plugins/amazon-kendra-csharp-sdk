using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceIndexesApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceIndexesApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceIndexesApi>
{
    private XAmzTargetAwsKendraFrontendServiceIndexesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceIndexesApi AwsKendraFrontendServiceCreateIndex = new(
        "AWSKendraFrontendService.CreateIndex");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateIndex,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceCreateIndex => onAwsKendraFrontendServiceCreateIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateIndex, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceCreateIndex) onAwsKendraFrontendServiceCreateIndex();
        else otherwise(Value);
    }
}
