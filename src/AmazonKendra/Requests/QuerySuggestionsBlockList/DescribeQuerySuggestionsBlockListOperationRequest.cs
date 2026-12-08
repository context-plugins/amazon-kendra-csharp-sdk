using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.QuerySuggestionsBlockList;

/// <summary>
/// The inputs of the DescribeQuerySuggestionsBlockList operation.
/// </summary>
public sealed record DescribeQuerySuggestionsBlockListOperationRequest
{
    public required XAmzTargetDescribeQuerySuggestionsBlockList XAmzTarget { get; init; }
}
