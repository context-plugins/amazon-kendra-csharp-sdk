using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record ExperienceEntitiesSummary
{
    /// <summary>
    /// The identifier of a user or group in your IAM Identity Center identity source. For example, a user ID could be an email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// Shows the type as User or Group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityType")]
    public EntityTypeExperienceEntitiesSummary? EntityType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisplayData")]
    public EntityDisplayData? DisplayData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
