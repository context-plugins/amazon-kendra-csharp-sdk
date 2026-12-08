using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SpellCorrectionConfiguration
{
    /// <summary>
    /// TRUE to suggest spell corrections for queries.
    /// </summary>
    [JsonPropertyName("IncludeQuerySpellCheckSuggestions")]
    public required bool IncludeQuerySpellCheckSuggestions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
