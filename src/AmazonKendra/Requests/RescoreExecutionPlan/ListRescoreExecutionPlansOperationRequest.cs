using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.RescoreExecutionPlan;

/// <summary>
/// The inputs of the ListRescoreExecutionPlans operation.
/// </summary>
public sealed record ListRescoreExecutionPlansOperationRequest
{
    public required XAmzTargetListRescoreExecutionPlans XAmzTarget { get; init; }
}
