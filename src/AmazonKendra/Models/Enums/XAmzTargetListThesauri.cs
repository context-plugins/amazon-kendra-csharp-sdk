using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListThesauri>))]
public sealed class XAmzTargetListThesauri : OpenStringEnum<XAmzTargetListThesauri>
{
    private XAmzTargetListThesauri(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListThesauri AwsKendraFrontendServiceListThesauri = new(
        "AWSKendraFrontendService.ListThesauri");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceListThesauri,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceListThesauri => onAwsKendraFrontendServiceListThesauri(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceListThesauri, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceListThesauri) onAwsKendraFrontendServiceListThesauri();
        else otherwise(Value);
    }
}
