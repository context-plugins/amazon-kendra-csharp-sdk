using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the ListThesauri operation.
/// </summary>
public sealed record ListThesauriOperationRequest
{
    public required XAmzTargetListThesauri XAmzTarget { get; init; }
}
