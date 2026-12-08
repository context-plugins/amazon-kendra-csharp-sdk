using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRescoreExecutionPlans>))]
public sealed class XAmzTargetListRescoreExecutionPlans : OpenStringEnum<XAmzTargetListRescoreExecutionPlans>
{
    private XAmzTargetListRescoreExecutionPlans(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRescoreExecutionPlans AwsKendraRerankingFrontendServiceListRescoreExecutionPlans = new(
        "AWSKendraRerankingFrontendService.ListRescoreExecutionPlans");

    public TResult Match<TResult>(Func<TResult> onAwsKendraRerankingFrontendServiceListRescoreExecutionPlans,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraRerankingFrontendServiceListRescoreExecutionPlans => onAwsKendraRerankingFrontendServiceListRescoreExecutionPlans(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraRerankingFrontendServiceListRescoreExecutionPlans, Action<string> otherwise)
    {
        if (this ==
            AwsKendraRerankingFrontendServiceListRescoreExecutionPlans) onAwsKendraRerankingFrontendServiceListRescoreExecutionPlans();
        else otherwise(Value);
    }
}
