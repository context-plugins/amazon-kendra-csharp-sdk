using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi>))]
public sealed class XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi : OpenStringEnum<XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi>
{
    private XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi AwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan = new(
        "AWSKendraRerankingFrontendService.CreateRescoreExecutionPlan");

    public TResult Match<TResult>(Func<TResult> onAwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan => onAwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan, Action<string> otherwise)
    {
        if (this ==
            AwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan) onAwsKendraRerankingFrontendServiceCreateRescoreExecutionPlan();
        else otherwise(Value);
    }
}
