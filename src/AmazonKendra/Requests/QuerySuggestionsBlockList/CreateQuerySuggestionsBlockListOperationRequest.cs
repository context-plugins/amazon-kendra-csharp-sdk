using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.QuerySuggestionsBlockList;

/// <summary>
/// The inputs of the CreateQuerySuggestionsBlockList operation.
/// </summary>
public sealed record CreateQuerySuggestionsBlockListOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceQuerySuggestionsBlockListApi XAmzTarget { get; init; }
}
