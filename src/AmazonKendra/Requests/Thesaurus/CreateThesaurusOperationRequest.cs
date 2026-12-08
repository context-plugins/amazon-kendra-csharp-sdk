using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Thesaurus;

/// <summary>
/// The inputs of the CreateThesaurus operation.
/// </summary>
public sealed record CreateThesaurusOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceThesaurusApi XAmzTarget { get; init; }
}
