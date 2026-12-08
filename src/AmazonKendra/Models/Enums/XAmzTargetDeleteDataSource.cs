using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteDataSource>))]
public sealed class XAmzTargetDeleteDataSource : OpenStringEnum<XAmzTargetDeleteDataSource>
{
    private XAmzTargetDeleteDataSource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteDataSource AwsKendraFrontendServiceDeleteDataSource = new(
        "AWSKendraFrontendService.DeleteDataSource");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeleteDataSource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDeleteDataSource => onAwsKendraFrontendServiceDeleteDataSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeleteDataSource, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDeleteDataSource) onAwsKendraFrontendServiceDeleteDataSource();
        else otherwise(Value);
    }
}
