using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.FeaturedResultsSetApi;

/// <summary>
/// The inputs of the UpdateFeaturedResultsSet operation.
/// </summary>
public sealed record UpdateFeaturedResultsSetOperationRequest
{
    public required XAmzTargetUpdateFeaturedResultsSet XAmzTarget { get; init; }
}
