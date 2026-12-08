using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteRescoreExecutionPlan>))]
public sealed class XAmzTargetDeleteRescoreExecutionPlan : OpenStringEnum<XAmzTargetDeleteRescoreExecutionPlan>
{
    private XAmzTargetDeleteRescoreExecutionPlan(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteRescoreExecutionPlan AwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan = new(
        "AWSKendraRerankingFrontendService.DeleteRescoreExecutionPlan");

    public TResult Match<TResult>(Func<TResult> onAwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan => onAwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan, Action<string> otherwise)
    {
        if (this ==
            AwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan) onAwsKendraRerankingFrontendServiceDeleteRescoreExecutionPlan();
        else otherwise(Value);
    }
}
