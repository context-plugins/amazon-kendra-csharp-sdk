using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record KendraRankingDocument
{
    /// <summary>
    /// The identifier of the document from the search service.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The optional group identifier of the document from the search service. Documents with the same group identifier are grouped together and processed as one document within the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// The title of the search service's document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Title")]
    public string? Title { get; init; }

    /// <summary>
    /// The body text of the search service's document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Body")]
    public string? Body { get; init; }

    /// <summary>
    /// The title of the search service's document represented as a list of tokens or words. You must choose to provide Title or TokenizedTitle. You cannot provide both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenizedTitle")]
    public IReadOnlyList<string>? TokenizedTitle { get; init; }

    /// <summary>
    /// The body text of the search service's document represented as a list of tokens or words. You must choose to provide Body or TokenizedBody. You cannot provide both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenizedBody")]
    public IReadOnlyList<string>? TokenizedBody { get; init; }

    /// <summary>
    /// The original document score or rank from the search service. Amazon Kendra Intelligent Ranking gives the document a new score or rank based on its intelligent search algorithms.
    /// </summary>
    [JsonPropertyName("OriginalScore")]
    public required double OriginalScore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KendraRankingDocument? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && GroupId.ValueEquals(other.GroupId)
            && Title.ValueEquals(other.Title)
            && Body.ValueEquals(other.Body)
            && TokenizedTitle.ValueEquals(other.TokenizedTitle)
            && TokenizedBody.ValueEquals(other.TokenizedBody)
            && OriginalScore.ValueEquals(other.OriginalScore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(GroupId);
        hash.AddValue(Title);
        hash.AddValue(Body);
        hash.AddValue(TokenizedTitle);
        hash.AddValue(TokenizedBody);
        hash.AddValue(OriginalScore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
