using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the AssociateEntitiesToExperience operation.
/// </summary>
public sealed record AssociateEntitiesToExperienceOperationRequest
{
    public required XAmzTargetAssociateEntitiesToExperience XAmzTarget { get; init; }
}
