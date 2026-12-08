using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRescoreExecutionPlan>))]
public sealed class XAmzTargetDescribeRescoreExecutionPlan : OpenStringEnum<XAmzTargetDescribeRescoreExecutionPlan>
{
    private XAmzTargetDescribeRescoreExecutionPlan(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRescoreExecutionPlan AwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan = new(
        "AWSKendraRerankingFrontendService.DescribeRescoreExecutionPlan");

    public TResult Match<TResult>(Func<TResult> onAwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan => onAwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan, Action<string> otherwise)
    {
        if (this ==
            AwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan) onAwsKendraRerankingFrontendServiceDescribeRescoreExecutionPlan();
        else otherwise(Value);
    }
}
