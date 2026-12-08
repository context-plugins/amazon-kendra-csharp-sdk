using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.PrincipalMapping;

/// <summary>
/// The inputs of the DescribePrincipalMapping operation.
/// </summary>
public sealed record DescribePrincipalMappingOperationRequest
{
    public required XAmzTargetDescribePrincipalMapping XAmzTarget { get; init; }
}
