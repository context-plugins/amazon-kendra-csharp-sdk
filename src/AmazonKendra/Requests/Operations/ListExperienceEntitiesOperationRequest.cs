using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the ListExperienceEntities operation.
/// </summary>
public sealed record ListExperienceEntitiesOperationRequest
{
    public required XAmzTargetListExperienceEntities XAmzTarget { get; init; }
}
