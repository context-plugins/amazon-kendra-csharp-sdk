using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the DescribeQuerySuggestionsConfig operation.
/// </summary>
public sealed record DescribeQuerySuggestionsConfigOperationRequest
{
    public required XAmzTargetDescribeQuerySuggestionsConfig XAmzTarget { get; init; }
}
