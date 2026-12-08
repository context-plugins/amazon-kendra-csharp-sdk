using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Thesaurus;

/// <summary>
/// The inputs of the DescribeThesaurus operation.
/// </summary>
public sealed record DescribeThesaurusOperationRequest
{
    public required XAmzTargetDescribeThesaurus XAmzTarget { get; init; }
}
