using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDataSources>))]
public sealed class XAmzTargetListDataSources : OpenStringEnum<XAmzTargetListDataSources>
{
    private XAmzTargetListDataSources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDataSources AwsKendraFrontendServiceListDataSources = new(
        "AWSKendraFrontendService.ListDataSources");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListDataSources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceListDataSources => onAwsKendraFrontendServiceListDataSources(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListDataSources, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListDataSources) onAwsKendraFrontendServiceListDataSources();
        else otherwise(Value);
    }
}
