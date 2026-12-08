using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.DataSources;

/// <summary>
/// The inputs of the ListDataSources operation.
/// </summary>
public sealed record ListDataSourcesOperationRequest
{
    public required XAmzTargetListDataSources XAmzTarget { get; init; }
}
