using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the ListIndices operation.
/// </summary>
public sealed record ListIndicesOperationRequest
{
    public required XAmzTargetListIndices XAmzTarget { get; init; }
}
