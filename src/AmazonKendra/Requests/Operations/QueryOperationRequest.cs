using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the Query operation.
/// </summary>
public sealed record QueryOperationRequest
{
    public required XAmzTargetQuery XAmzTarget { get; init; }
}
