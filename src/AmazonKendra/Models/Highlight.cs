using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record Highlight
{
    /// <summary>
    /// The zero-based location in the response string where the highlight starts.
    /// </summary>
    [JsonPropertyName("BeginOffset")]
    public required int BeginOffset { get; init; }

    /// <summary>
    /// The zero-based location in the response string where the highlight ends.
    /// </summary>
    [JsonPropertyName("EndOffset")]
    public required int EndOffset { get; init; }

    /// <summary>
    /// Indicates whether the response is the best response. True if this is the best response; otherwise, false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopAnswer")]
    public bool? TopAnswer { get; init; }

    /// <summary>
    /// The highlight type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAwsKendraFrontendServiceOperationsApi? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
