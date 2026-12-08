using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateRescoreExecutionPlan>))]
public sealed class XAmzTargetUpdateRescoreExecutionPlan : OpenStringEnum<XAmzTargetUpdateRescoreExecutionPlan>
{
    private XAmzTargetUpdateRescoreExecutionPlan(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateRescoreExecutionPlan AwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan = new(
        "AWSKendraRerankingFrontendService.UpdateRescoreExecutionPlan");

    public TResult Match<TResult>(Func<TResult> onAwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan => onAwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan, Action<string> otherwise)
    {
        if (this ==
            AwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan) onAwsKendraRerankingFrontendServiceUpdateRescoreExecutionPlan();
        else otherwise(Value);
    }
}
