using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSubmitFeedback>))]
public sealed class XAmzTargetSubmitFeedback : OpenStringEnum<XAmzTargetSubmitFeedback>
{
    private XAmzTargetSubmitFeedback(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSubmitFeedback AwsKendraFrontendServiceSubmitFeedback = new(
        "AWSKendraFrontendService.SubmitFeedback");

    public TResult Match<TResult>(Func<TResult> onAwsKendraFrontendServiceSubmitFeedback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsKendraFrontendServiceSubmitFeedback => onAwsKendraFrontendServiceSubmitFeedback(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraFrontendServiceSubmitFeedback, Action<string> otherwise)
    {
        if (this == AwsKendraFrontendServiceSubmitFeedback) onAwsKendraFrontendServiceSubmitFeedback();
        else otherwise(Value);
    }
}
