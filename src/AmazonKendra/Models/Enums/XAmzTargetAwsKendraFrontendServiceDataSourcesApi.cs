using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceDataSourcesApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceDataSourcesApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceDataSourcesApi>
{
    private XAmzTargetAwsKendraFrontendServiceDataSourcesApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceDataSourcesApi AwsKendraFrontendServiceCreateDataSource = new(
        "AWSKendraFrontendService.CreateDataSource");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceCreateDataSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceCreateDataSource => onAwsKendraFrontendServiceCreateDataSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceCreateDataSource, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceCreateDataSource) onAwsKendraFrontendServiceCreateDataSource();
        else otherwise(Value);
    }
}
