using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Thesaurus;

/// <summary>
/// The inputs of the DeleteThesaurus operation.
/// </summary>
public sealed record DeleteThesaurusOperationRequest
{
    public required XAmzTargetDeleteThesaurus XAmzTarget { get; init; }
}
