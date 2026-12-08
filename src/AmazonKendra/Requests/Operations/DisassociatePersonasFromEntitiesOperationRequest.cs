using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the DisassociatePersonasFromEntities operation.
/// </summary>
public sealed record DisassociatePersonasFromEntitiesOperationRequest
{
    public required XAmzTargetDisassociatePersonasFromEntities XAmzTarget { get; init; }
}
