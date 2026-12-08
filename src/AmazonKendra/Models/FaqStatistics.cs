using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record FaqStatistics
{
    /// <summary>
    /// The total number of FAQ questions and answers for an index.
    /// </summary>
    [JsonPropertyName("IndexedQuestionAnswersCount")]
    public required int IndexedQuestionAnswersCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
