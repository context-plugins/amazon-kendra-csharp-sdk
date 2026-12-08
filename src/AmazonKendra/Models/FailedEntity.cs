using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record FailedEntity
{
    /// <summary>
    /// The identifier of the user or group in your IAM Identity Center identity source. For example, a user ID could be an email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntityId")]
    public string? EntityId { get; init; }

    /// <summary>
    /// The reason the user or group in your IAM Identity Center identity source failed to properly configure with your Amazon Kendra experience.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
