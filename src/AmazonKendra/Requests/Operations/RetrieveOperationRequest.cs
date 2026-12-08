using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the Retrieve operation.
/// </summary>
public sealed record RetrieveOperationRequest
{
    public required XAmzTargetRetrieve XAmzTarget { get; init; }
}
