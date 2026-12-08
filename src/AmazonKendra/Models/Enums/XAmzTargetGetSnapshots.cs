using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSnapshots>))]
public sealed class XAmzTargetGetSnapshots : OpenStringEnum<XAmzTargetGetSnapshots>
{
    private XAmzTargetGetSnapshots(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSnapshots AwsKendraFrontendServiceGetSnapshots = new(
        "AWSKendraFrontendService.GetSnapshots");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceGetSnapshots,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceGetSnapshots => onAwsKendraFrontendServiceGetSnapshots(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceGetSnapshots, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceGetSnapshots) onAwsKendraFrontendServiceGetSnapshots();
        else otherwise(Value);
    }
}
