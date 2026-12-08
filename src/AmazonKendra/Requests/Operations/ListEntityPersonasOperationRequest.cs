using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the ListEntityPersonas operation.
/// </summary>
public sealed record ListEntityPersonasOperationRequest
{
    public required XAmzTargetListEntityPersonas XAmzTarget { get; init; }
}
