using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.FeaturedResultsSetApi;

/// <summary>
/// The inputs of the DescribeFeaturedResultsSet operation.
/// </summary>
public sealed record DescribeFeaturedResultsSetOperationRequest
{
    public required XAmzTargetDescribeFeaturedResultsSet XAmzTarget { get; init; }
}
