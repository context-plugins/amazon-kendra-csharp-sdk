using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSourceSyncJobApi;

/// <summary>
/// The inputs of the StopDataSourceSyncJob operation.
/// </summary>
public sealed record StopDataSourceSyncJobOperationRequest
{
    public required XAmzTargetStopDataSourceSyncJob XAmzTarget { get; init; }
}
