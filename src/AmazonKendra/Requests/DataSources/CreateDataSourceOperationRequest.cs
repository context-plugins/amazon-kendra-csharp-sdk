using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSources;

/// <summary>
/// The inputs of the CreateDataSource operation.
/// </summary>
public sealed record CreateDataSourceOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceDataSourcesApi XAmzTarget { get; init; }
}
