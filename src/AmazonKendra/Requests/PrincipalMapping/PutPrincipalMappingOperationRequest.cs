using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.PrincipalMapping;

/// <summary>
/// The inputs of the PutPrincipalMapping operation.
/// </summary>
public sealed record PutPrincipalMappingOperationRequest
{
    public required XAmzTargetPutPrincipalMapping XAmzTarget { get; init; }
}
