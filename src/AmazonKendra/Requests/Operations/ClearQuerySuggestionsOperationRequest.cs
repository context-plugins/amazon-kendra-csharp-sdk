using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the ClearQuerySuggestions operation.
/// </summary>
public sealed record ClearQuerySuggestionsOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceOperationsApi XAmzTarget { get; init; }
}
