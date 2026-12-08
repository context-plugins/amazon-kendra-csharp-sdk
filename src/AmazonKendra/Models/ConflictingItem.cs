using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ConflictingItem
{
    /// <summary>
    /// The text of the conflicting query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryText")]
    public string? QueryText { get; init; }

    /// <summary>
    /// The name for the set of featured results that the conflicting query belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SetName")]
    public string? SetName { get; init; }

    /// <summary>
    /// The identifier of the set of featured results that the conflicting query belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SetId")]
    public string? SetId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
