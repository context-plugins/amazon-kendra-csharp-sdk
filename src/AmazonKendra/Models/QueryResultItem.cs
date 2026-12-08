using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record QueryResultItem
{
    /// <summary>
    /// The unique identifier for the query result item id (Id) and the query result item document id (DocumentId) combined. The value of this field changes with every request, even when you have the same documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The type of document within the response. For example, a response could include a question-answer that's relevant to the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeQueryResultItem? Type { get; init; }

    /// <summary>
    /// If the Type of document within the response is ANSWER, then it is either a TABLE answer or TEXT answer. If it's a table answer, a table excerpt is returned in TableExcerpt. If it's a text answer, a text excerpt is returned in DocumentExcerpt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Format")]
    public Format? Format { get; init; }

    /// <summary>
    /// One or more additional fields/attributes associated with the query result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalAttributes")]
    public IReadOnlyList<AdditionalResultAttribute>? AdditionalAttributes { get; init; }

    /// <summary>
    /// The identifier for the document.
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
    /// An array of document fields/attributes assigned to a document in the search results. For example, the document author (_author) or the source URI (_source_uri) of the document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentAttributes")]
    public IReadOnlyList<DocumentAttribute>? DocumentAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScoreAttributes")]
    public ScoreAttributes? ScoreAttributes { get; init; }

    /// <summary>
    /// A token that identifies a particular result from a particular query. Use this token to provide click-through feedback for the result. For more information, see Submitting feedback.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FeedbackToken")]
    public string? FeedbackToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TableExcerpt")]
    public TableExcerpt? TableExcerpt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CollapsedResultDetail")]
    public CollapsedResultDetail? CollapsedResultDetail { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueryResultItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Type.ValueEquals(other.Type)
            && Format.ValueEquals(other.Format)
            && AdditionalAttributes.ValueEquals(other.AdditionalAttributes)
            && DocumentId.ValueEquals(other.DocumentId)
            && DocumentTitle.ValueEquals(other.DocumentTitle)
            && DocumentExcerpt.ValueEquals(other.DocumentExcerpt)
            && DocumentUri.ValueEquals(other.DocumentUri)
            && DocumentAttributes.ValueEquals(other.DocumentAttributes)
            && ScoreAttributes.ValueEquals(other.ScoreAttributes)
            && FeedbackToken.ValueEquals(other.FeedbackToken)
            && TableExcerpt.ValueEquals(other.TableExcerpt)
            && CollapsedResultDetail.ValueEquals(other.CollapsedResultDetail)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Type);
        hash.AddValue(Format);
        hash.AddValue(AdditionalAttributes);
        hash.AddValue(DocumentId);
        hash.AddValue(DocumentTitle);
        hash.AddValue(DocumentExcerpt);
        hash.AddValue(DocumentUri);
        hash.AddValue(DocumentAttributes);
        hash.AddValue(ScoreAttributes);
        hash.AddValue(FeedbackToken);
        hash.AddValue(TableExcerpt);
        hash.AddValue(CollapsedResultDetail);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
