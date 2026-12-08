using AmazonKendra.Models.Enums;

namespace AmazonKendra.Requests.Experience;

/// <summary>
/// The inputs of the DeleteExperience operation.
/// </summary>
public sealed record DeleteExperienceOperationRequest
{
    public required XAmzTargetDeleteExperience XAmzTarget { get; init; }
}
