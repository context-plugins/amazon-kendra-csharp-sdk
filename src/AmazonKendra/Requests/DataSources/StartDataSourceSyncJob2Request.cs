using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSources;

/// <summary>
/// The inputs of the StartDataSourceSyncJob2 operation.
/// </summary>
public sealed record StartDataSourceSyncJob2Request
{
    public required XAmzTargetStartDataSourceSyncJob XAmzTarget { get; init; }
}
