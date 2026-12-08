using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.RescoreExecutionPlan;

/// <summary>
/// The inputs of the DeleteRescoreExecutionPlan operation.
/// </summary>
public sealed record DeleteRescoreExecutionPlanOperationRequest
{
    public required XAmzTargetDeleteRescoreExecutionPlan XAmzTarget { get; init; }
}
