using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.FeaturedResultsSetApi;

/// <summary>
/// The inputs of the ListFeaturedResultsSets operation.
/// </summary>
public sealed record ListFeaturedResultsSetsOperationRequest
{
    public required XAmzTargetListFeaturedResultsSets XAmzTarget { get; init; }
}
