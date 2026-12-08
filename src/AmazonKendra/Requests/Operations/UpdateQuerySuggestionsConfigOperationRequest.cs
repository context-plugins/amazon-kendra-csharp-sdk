using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the UpdateQuerySuggestionsConfig operation.
/// </summary>
public sealed record UpdateQuerySuggestionsConfigOperationRequest
{
    public required XAmzTargetUpdateQuerySuggestionsConfig XAmzTarget { get; init; }
}
