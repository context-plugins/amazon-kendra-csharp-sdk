using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Faqs;

/// <summary>
/// The inputs of the DeleteFaq operation.
/// </summary>
public sealed record DeleteFaqOperationRequest
{
    public required XAmzTargetDeleteFaq XAmzTarget { get; init; }
}
