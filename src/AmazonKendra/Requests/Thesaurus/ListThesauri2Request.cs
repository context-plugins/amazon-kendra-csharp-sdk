using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Thesaurus;

/// <summary>
/// The inputs of the ListThesauri2 operation.
/// </summary>
public sealed record ListThesauri2Request
{
    public required XAmzTargetListThesauri XAmzTarget { get; init; }
}
