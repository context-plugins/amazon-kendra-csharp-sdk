using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the DisassociateEntitiesFromExperience operation.
/// </summary>
public sealed record DisassociateEntitiesFromExperienceOperationRequest
{
    public required XAmzTargetDisassociateEntitiesFromExperience XAmzTarget { get; init; }
}
