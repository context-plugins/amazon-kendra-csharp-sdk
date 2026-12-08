using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Experience;

/// <summary>
/// The inputs of the ListExperiences operation.
/// </summary>
public sealed record ListExperiencesOperationRequest
{
    public required XAmzTargetListExperiences XAmzTarget { get; init; }
}
