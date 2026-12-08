using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Faqs;

/// <summary>
/// The inputs of the CreateFaq operation.
/// </summary>
public sealed record CreateFaqOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceFaqsApi XAmzTarget { get; init; }
}
