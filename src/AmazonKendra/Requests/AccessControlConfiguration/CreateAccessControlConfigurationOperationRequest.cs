using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.AccessControlConfiguration;

/// <summary>
/// The inputs of the CreateAccessControlConfiguration operation.
/// </summary>
public sealed record CreateAccessControlConfigurationOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
