using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.FeaturedResultsSetApi;

/// <summary>
/// The inputs of the BatchDeleteFeaturedResultsSet operation.
/// </summary>
public sealed record BatchDeleteFeaturedResultsSetOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceFeaturedResultsSetApi XAmzTarget { get; init; }
}
