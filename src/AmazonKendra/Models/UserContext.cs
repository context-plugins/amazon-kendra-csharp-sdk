using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record UserContext
{
    /// <summary>
    /// The user context token for filtering search results for a user. It must be a JWT or a JSON token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Token")]
    public string? Token { get; init; }

    /// <summary>
    /// The identifier of the user you want to filter search results based on their access to documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserId")]
    public string? UserId { get; init; }

    /// <summary>
    /// The list of groups you want to filter search results based on the groups' access to documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    /// <summary>
    /// The list of data source groups you want to filter search results based on groups' access to documents in that data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceGroups")]
    public IReadOnlyList<DataSourceGroup>? DataSourceGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserContext? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Token.ValueEquals(other.Token)
            && UserId.ValueEquals(other.UserId)
            && Groups.ValueEquals(other.Groups)
            && DataSourceGroups.ValueEquals(other.DataSourceGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Token);
        hash.AddValue(UserId);
        hash.AddValue(Groups);
        hash.AddValue(DataSourceGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
