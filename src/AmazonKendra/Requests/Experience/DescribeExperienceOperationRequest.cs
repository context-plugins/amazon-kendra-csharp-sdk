using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Experience;

/// <summary>
/// The inputs of the DescribeExperience operation.
/// </summary>
public sealed record DescribeExperienceOperationRequest
{
    public required XAmzTargetDescribeExperience XAmzTarget { get; init; }
}
