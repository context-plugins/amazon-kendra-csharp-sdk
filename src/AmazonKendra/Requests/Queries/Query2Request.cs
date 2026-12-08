using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Queries;

/// <summary>
/// The inputs of the Query2 operation.
/// </summary>
public sealed record Query2Request
{
    public required XAmzTargetQuery XAmzTarget { get; init; }
}
