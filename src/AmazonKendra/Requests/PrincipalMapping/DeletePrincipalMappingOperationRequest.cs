using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.PrincipalMapping;

/// <summary>
/// The inputs of the DeletePrincipalMapping operation.
/// </summary>
public sealed record DeletePrincipalMappingOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServicePrincipalMappingApi XAmzTarget { get; init; }
}
