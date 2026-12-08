using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.QuerySuggestionsBlockList;

/// <summary>
/// The inputs of the DeleteQuerySuggestionsBlockList operation.
/// </summary>
public sealed record DeleteQuerySuggestionsBlockListOperationRequest
{
    public required XAmzTargetDeleteQuerySuggestionsBlockList XAmzTarget { get; init; }
}
