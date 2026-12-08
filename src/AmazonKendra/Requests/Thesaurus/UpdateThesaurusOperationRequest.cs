using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Thesaurus;

/// <summary>
/// The inputs of the UpdateThesaurus operation.
/// </summary>
public sealed record UpdateThesaurusOperationRequest
{
    public required XAmzTargetUpdateThesaurus XAmzTarget { get; init; }
}
