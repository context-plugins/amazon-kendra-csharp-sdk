using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Indexes;

/// <summary>
/// The inputs of the DescribeIndex operation.
/// </summary>
public sealed record DescribeIndexOperationRequest
{
    public required XAmzTargetDescribeIndex XAmzTarget { get; init; }
}
