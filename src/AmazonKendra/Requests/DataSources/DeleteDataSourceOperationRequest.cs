using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSources;

/// <summary>
/// The inputs of the DeleteDataSource operation.
/// </summary>
public sealed record DeleteDataSourceOperationRequest
{
    public required XAmzTargetDeleteDataSource XAmzTarget { get; init; }
}
