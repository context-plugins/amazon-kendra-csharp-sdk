using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.QuerySuggestionsBlockList;

/// <summary>
/// The inputs of the UpdateQuerySuggestionsBlockList operation.
/// </summary>
public sealed record UpdateQuerySuggestionsBlockListOperationRequest
{
    public required XAmzTargetUpdateQuerySuggestionsBlockList XAmzTarget { get; init; }
}
