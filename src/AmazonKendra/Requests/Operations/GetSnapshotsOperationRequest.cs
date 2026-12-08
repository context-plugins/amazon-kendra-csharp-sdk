using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the GetSnapshots operation.
/// </summary>
public sealed record GetSnapshotsOperationRequest
{
    public required XAmzTargetGetSnapshots XAmzTarget { get; init; }
}
