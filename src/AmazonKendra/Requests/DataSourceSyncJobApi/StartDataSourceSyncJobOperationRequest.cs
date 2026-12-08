using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSourceSyncJobApi;

/// <summary>
/// The inputs of the StartDataSourceSyncJob operation.
/// </summary>
public sealed record StartDataSourceSyncJobOperationRequest
{
    public required XAmzTargetStartDataSourceSyncJob XAmzTarget { get; init; }
}
