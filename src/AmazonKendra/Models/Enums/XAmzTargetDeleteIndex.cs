using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteIndex>))]
public sealed class XAmzTargetDeleteIndex : OpenStringEnum<XAmzTargetDeleteIndex>
{
    private XAmzTargetDeleteIndex(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteIndex AwsKendraFrontendServiceDeleteIndex = new(
        "AWSKendraFrontendService.DeleteIndex");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceDeleteIndex,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceDeleteIndex => onAwsKendraFrontendServiceDeleteIndex(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceDeleteIndex, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceDeleteIndex) onAwsKendraFrontendServiceDeleteIndex();
        else otherwise(Value);
    }
}
