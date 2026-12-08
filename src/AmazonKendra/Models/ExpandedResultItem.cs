using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ExpandedResultItem
{
    /// <summary>
    /// The identifier for the expanded result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The idenitifier of the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentId")]
    public string? DocumentId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentTitle")]
    public TextWithHighlights? DocumentTitle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentExcerpt")]
    public TextWithHighlights? DocumentExcerpt { get; init; }

    /// <summary>
    /// The URI of the original location of the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentURI")]
    public string? DocumentUri { get; init; }

    /// <summary>
    /// An array of document attributes assigned to a document in the search results. For example, the document author ("_author") or the source URI ("_source_uri") of the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentAttributes")]
    public IReadOnlyList<DocumentAttribute>? DocumentAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExpandedResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && DocumentId.ValueEquals(other.DocumentId)
            && DocumentTitle.ValueEquals(other.DocumentTitle)
            && DocumentExcerpt.ValueEquals(other.DocumentExcerpt)
            && DocumentUri.ValueEquals(other.DocumentUri)
            && DocumentAttributes.ValueEquals(other.DocumentAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(DocumentId);
        hash.AddValue(DocumentTitle);
        hash.AddValue(DocumentExcerpt);
        hash.AddValue(DocumentUri);
        hash.AddValue(DocumentAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
