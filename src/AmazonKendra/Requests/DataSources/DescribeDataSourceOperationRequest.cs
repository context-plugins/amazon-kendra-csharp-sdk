using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSources;

/// <summary>
/// The inputs of the DescribeDataSource operation.
/// </summary>
public sealed record DescribeDataSourceOperationRequest
{
    public required XAmzTargetDescribeDataSource XAmzTarget { get; init; }
}
