using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the Rescore operation.
/// </summary>
public sealed record RescoreOperationRequest
{
    public required XAmzTargetRescore XAmzTarget { get; init; }
}
