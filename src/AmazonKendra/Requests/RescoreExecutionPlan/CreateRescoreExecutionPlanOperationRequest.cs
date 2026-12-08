using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.RescoreExecutionPlan;

/// <summary>
/// The inputs of the CreateRescoreExecutionPlan operation.
/// </summary>
public sealed record CreateRescoreExecutionPlanOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceRescoreExecutionPlanApi XAmzTarget { get; init; }
}
