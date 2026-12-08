using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Indexes;

/// <summary>
/// The inputs of the UpdateIndex operation.
/// </summary>
public sealed record UpdateIndexOperationRequest
{
    public required XAmzTargetUpdateIndex XAmzTarget { get; init; }
}
