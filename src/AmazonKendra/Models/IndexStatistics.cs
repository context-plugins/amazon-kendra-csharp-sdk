using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record IndexStatistics
{
    [JsonPropertyName("FaqStatistics")]
    public required FaqStatistics FaqStatistics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("TextDocumentStatistics")]
    public required TextDocumentStatistics TextDocumentStatistics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
