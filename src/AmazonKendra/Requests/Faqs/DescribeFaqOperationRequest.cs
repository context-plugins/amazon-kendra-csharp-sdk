using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Faqs;

/// <summary>
/// The inputs of the DescribeFaq operation.
/// </summary>
public sealed record DescribeFaqOperationRequest
{
    public required XAmzTargetDescribeFaq XAmzTarget { get; init; }
}
