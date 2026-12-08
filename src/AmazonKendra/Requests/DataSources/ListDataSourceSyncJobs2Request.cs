using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSources;

/// <summary>
/// The inputs of the ListDataSourceSyncJobs2 operation.
/// </summary>
public sealed record ListDataSourceSyncJobs2Request
{
    public required XAmzTargetListDataSourceSyncJobs XAmzTarget { get; init; }
}
