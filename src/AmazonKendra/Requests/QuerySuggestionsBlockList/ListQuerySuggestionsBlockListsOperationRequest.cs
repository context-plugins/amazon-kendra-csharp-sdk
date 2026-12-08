using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.QuerySuggestionsBlockList;

/// <summary>
/// The inputs of the ListQuerySuggestionsBlockLists operation.
/// </summary>
public sealed record ListQuerySuggestionsBlockListsOperationRequest
{
    public required XAmzTargetListQuerySuggestionsBlockLists XAmzTarget { get; init; }
}
