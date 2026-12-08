using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record FeaturedResultsItem
{
    /// <summary>
    /// The identifier of the featured result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The type of document within the featured result response. For example, a response could include a question-answer type that's relevant to the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeFeaturedResultsItem? Type { get; init; }

    /// <summary>
    /// One or more additional attributes associated with the featured result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAttributes")]
    public IReadOnlyList<AdditionalResultAttribute>? AdditionalAttributes { get; init; }

    /// <summary>
    /// The identifier of the featured document.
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
    /// The source URI location of the featured document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentURI")]
    public string? DocumentUri { get; init; }

    /// <summary>
    /// An array of document attributes assigned to a featured document in the search results. For example, the document author (_author) or the source URI (_source_uri) of the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentAttributes")]
    public IReadOnlyList<DocumentAttribute>? DocumentAttributes { get; init; }

    /// <summary>
    /// A token that identifies a particular featured result from a particular query. Use this token to provide click-through feedback for the result. For more information, see Submitting feedback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeedbackToken")]
    public string? FeedbackToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FeaturedResultsItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Type.ValueEquals(other.Type)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && DocumentId.ValueEquals(other.DocumentId)
            && DocumentTitle.ValueEquals(other.DocumentTitle)
            && DocumentExcerpt.ValueEquals(other.DocumentExcerpt)
            && DocumentUri.ValueEquals(other.DocumentUri)
            && DocumentAttributes.ValueEquals(other.DocumentAttributes)
            && FeedbackToken.ValueEquals(other.FeedbackToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Type);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(DocumentId);
        hash.AddValue(DocumentTitle);
        hash.AddValue(DocumentExcerpt);
        hash.AddValue(DocumentUri);
        hash.AddValue(DocumentAttributes);
        hash.AddValue(FeedbackToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
