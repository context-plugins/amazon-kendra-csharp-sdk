using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.FeaturedResultsSetApi;

/// <summary>
/// The inputs of the CreateFeaturedResultsSet operation.
/// </summary>
public sealed record CreateFeaturedResultsSetOperationRequest
{
    public required XAmzTargetCreateFeaturedResultsSet XAmzTarget { get; init; }
}
