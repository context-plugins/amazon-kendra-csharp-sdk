using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDataSource>))]
public sealed class XAmzTargetUpdateDataSource : OpenStringEnum<XAmzTargetUpdateDataSource>
{
    private XAmzTargetUpdateDataSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDataSource AwsKendraFrontendServiceUpdateDataSource = new(
        "AWSKendraFrontendService.UpdateDataSource");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceUpdateDataSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceUpdateDataSource => onAwsKendraFrontendServiceUpdateDataSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceUpdateDataSource, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceUpdateDataSource) onAwsKendraFrontendServiceUpdateDataSource();
        else otherwise(Value);
    }
}
