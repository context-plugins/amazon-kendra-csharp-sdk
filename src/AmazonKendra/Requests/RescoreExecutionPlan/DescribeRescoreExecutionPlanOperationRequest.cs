using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.RescoreExecutionPlan;

/// <summary>
/// The inputs of the DescribeRescoreExecutionPlan operation.
/// </summary>
public sealed record DescribeRescoreExecutionPlanOperationRequest
{
    public required XAmzTargetDescribeRescoreExecutionPlan XAmzTarget { get; init; }
}
