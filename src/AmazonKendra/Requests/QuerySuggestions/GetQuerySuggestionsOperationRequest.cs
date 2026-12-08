using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.QuerySuggestions;

/// <summary>
/// The inputs of the GetQuerySuggestions operation.
/// </summary>
public sealed record GetQuerySuggestionsOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceQuerySuggestionsApi XAmzTarget { get; init; }
}
