using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Indexes;

/// <summary>
/// The inputs of the CreateIndex operation.
/// </summary>
public sealed record CreateIndexOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceIndexesApi XAmzTarget { get; init; }
}
