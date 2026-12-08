using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Queries;

/// <summary>
/// The inputs of the Retrieve2 operation.
/// </summary>
public sealed record Retrieve2Request
{
    public required XAmzTargetRetrieve XAmzTarget { get; init; }
}
