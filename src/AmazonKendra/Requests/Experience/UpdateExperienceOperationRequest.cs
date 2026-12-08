using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Experience;

/// <summary>
/// The inputs of the UpdateExperience operation.
/// </summary>
public sealed record UpdateExperienceOperationRequest
{
    public required XAmzTargetUpdateExperience XAmzTarget { get; init; }
}
