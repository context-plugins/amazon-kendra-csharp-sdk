using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSourceSyncJobApi;

/// <summary>
/// The inputs of the ListDataSourceSyncJobs operation.
/// </summary>
public sealed record ListDataSourceSyncJobsOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceDataSourceSyncJobApi XAmzTarget { get; init; }
}
