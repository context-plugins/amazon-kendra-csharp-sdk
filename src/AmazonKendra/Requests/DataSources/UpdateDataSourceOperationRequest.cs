using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSources;

/// <summary>
/// The inputs of the UpdateDataSource operation.
/// </summary>
public sealed record UpdateDataSourceOperationRequest
{
    public required XAmzTargetUpdateDataSource XAmzTarget { get; init; }
}
