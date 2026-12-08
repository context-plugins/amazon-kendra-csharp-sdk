using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the ListGroupsOlderThanOrderingId operation.
/// </summary>
public sealed record ListGroupsOlderThanOrderingIdOperationRequest
{
    public required XAmzTargetListGroupsOlderThanOrderingId XAmzTarget { get; init; }
}
