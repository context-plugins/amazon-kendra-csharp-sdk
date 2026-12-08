using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.AccessControlConfiguration;

/// <summary>
/// The inputs of the ListAccessControlConfigurations operation.
/// </summary>
public sealed record ListAccessControlConfigurationsOperationRequest
{
    public required XAmzTargetListAccessControlConfigurations XAmzTarget { get; init; }
}
