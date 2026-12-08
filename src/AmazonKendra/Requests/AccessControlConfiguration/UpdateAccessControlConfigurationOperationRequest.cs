using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.AccessControlConfiguration;

/// <summary>
/// The inputs of the UpdateAccessControlConfiguration operation.
/// </summary>
public sealed record UpdateAccessControlConfigurationOperationRequest
{
    public required XAmzTargetUpdateAccessControlConfiguration XAmzTarget { get; init; }
}
