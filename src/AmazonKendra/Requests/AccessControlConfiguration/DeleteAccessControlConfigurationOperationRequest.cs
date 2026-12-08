using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.AccessControlConfiguration;

/// <summary>
/// The inputs of the DeleteAccessControlConfiguration operation.
/// </summary>
public sealed record DeleteAccessControlConfigurationOperationRequest
{
    public required XAmzTargetDeleteAccessControlConfiguration XAmzTarget { get; init; }
}
