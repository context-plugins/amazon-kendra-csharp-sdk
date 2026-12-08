using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Indexes;

/// <summary>
/// The inputs of the DeleteIndex operation.
/// </summary>
public sealed record DeleteIndexOperationRequest
{
    public required XAmzTargetDeleteIndex XAmzTarget { get; init; }
}
