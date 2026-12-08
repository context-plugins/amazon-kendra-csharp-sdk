using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Experience;

/// <summary>
/// The inputs of the CreateExperience operation.
/// </summary>
public sealed record CreateExperienceOperationRequest
{
    public required XAmzTargetAwsKendraFrontendServiceExperienceApi XAmzTarget { get; init; }
}
