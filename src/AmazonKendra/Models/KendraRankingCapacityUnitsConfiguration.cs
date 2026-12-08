using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record KendraRankingCapacityUnitsConfiguration
{
    /// <summary>
    /// The amount of extra capacity for your rescore execution plan. A single extra capacity unit for a rescore execution plan provides 0.01 rescore requests per second. You can add up to 1000 extra capacity units.
    /// </summary>
    [JsonPropertyName("RescoreCapacityUnits")]
    public required int RescoreCapacityUnits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
