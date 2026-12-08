using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the SubmitFeedback operation.
/// </summary>
public sealed record SubmitFeedbackOperationRequest
{
    public required XAmzTargetSubmitFeedback XAmzTarget { get; init; }
}
