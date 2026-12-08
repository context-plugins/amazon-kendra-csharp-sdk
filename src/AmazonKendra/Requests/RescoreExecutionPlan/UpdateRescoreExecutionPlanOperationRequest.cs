using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.RescoreExecutionPlan;

/// <summary>
/// The inputs of the UpdateRescoreExecutionPlan operation.
/// </summary>
public sealed record UpdateRescoreExecutionPlanOperationRequest
{
    public required XAmzTargetUpdateRescoreExecutionPlan XAmzTarget { get; init; }
}
