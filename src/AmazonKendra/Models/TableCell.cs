using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record TableCell
{
    /// <summary>
    /// The actual value or content within a table cell. A table cell could contain a date value of a year, or a string value of text, for example.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public string? Value { get; init; }

    /// <summary>
    /// TRUE if the response of the table cell is the top answer. This is the cell value or content with the highest confidence score or is the most relevant to the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TopAnswer")]
    public bool? TopAnswer { get; init; }

    /// <summary>
    /// TRUE means that the table cell has a high enough confidence and is relevant to the query, so the value or content should be highlighted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Highlighted")]
    public bool? Highlighted { get; init; }

    /// <summary>
    /// TRUE means that the table cell should be treated as a header.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Header")]
    public bool? Header { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
