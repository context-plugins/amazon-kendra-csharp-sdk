using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Operations;

/// <summary>
/// The inputs of the AssociatePersonasToEntities operation.
/// </summary>
public sealed record AssociatePersonasToEntitiesOperationRequest
{
    public required XAmzTargetAssociatePersonasToEntities XAmzTarget { get; init; }
}
