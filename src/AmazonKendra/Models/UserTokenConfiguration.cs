using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record UserTokenConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JwtTokenTypeConfiguration")]
    public JwtTokenTypeConfiguration? JwtTokenTypeConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JsonTokenTypeConfiguration")]
    public JsonTokenTypeConfiguration? JsonTokenTypeConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
