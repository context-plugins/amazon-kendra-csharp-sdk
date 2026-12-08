using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.AccessControlConfiguration;

/// <summary>
/// The inputs of the DescribeAccessControlConfiguration operation.
/// </summary>
public sealed record DescribeAccessControlConfigurationOperationRequest
{
    public required XAmzTargetDescribeAccessControlConfiguration XAmzTarget { get; init; }
}
