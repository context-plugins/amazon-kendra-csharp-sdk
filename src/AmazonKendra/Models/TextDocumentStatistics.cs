using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record TextDocumentStatistics
{
    /// <summary>
    /// The number of text documents indexed.
    /// </summary>
    [JsonPropertyName("IndexedTextDocumentsCount")]
    public required int IndexedTextDocumentsCount { get; init; }

    /// <summary>
    /// The total size, in bytes, of the indexed documents.
    /// </summary>
    [JsonPropertyName("IndexedTextBytes")]
    public required int IndexedTextBytes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
