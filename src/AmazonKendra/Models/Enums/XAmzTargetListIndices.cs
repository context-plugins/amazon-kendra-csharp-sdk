using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListIndices>))]
public sealed class XAmzTargetListIndices : OpenStringEnum<XAmzTargetListIndices>
{
    private XAmzTargetListIndices(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListIndices AwsKendraFrontendServiceListIndices = new(
        "AWSKendraFrontendService.ListIndices");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListIndices,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceListIndices => onAwsKendraFrontendServiceListIndices(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListIndices, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListIndices) onAwsKendraFrontendServiceListIndices();
        else otherwise(Value);
    }
}
