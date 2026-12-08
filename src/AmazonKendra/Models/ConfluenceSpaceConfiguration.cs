using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ConfluenceSpaceConfiguration
{
    /// <summary>
    /// TRUE to index personal spaces. You can add restrictions to items in personal spaces. If personal spaces are indexed, queries without user context information may return restricted items from a personal space in their results. For more information, see Filtering on user context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlPersonalSpaces")]
    public bool? CrawlPersonalSpaces { get; init; }

    /// <summary>
    /// TRUE to index archived spaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlArchivedSpaces")]
    public bool? CrawlArchivedSpaces { get; init; }

    /// <summary>
    /// A list of space keys for Confluence spaces. If you include a key, the blogs, documents, and attachments in the space are indexed. Spaces that aren't in the list aren't indexed. A space in the list must exist. Otherwise, Amazon Kendra logs an error when the data source is synchronized. If a space is in both the IncludeSpaces and the ExcludeSpaces list, the space is excluded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeSpaces")]
    public IReadOnlyList<string>? IncludeSpaces { get; init; }

    /// <summary>
    /// A list of space keys of Confluence spaces. If you include a key, the blogs, documents, and attachments in the space are not indexed. If a space is in both the ExcludeSpaces and the IncludeSpaces list, the space is excluded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeSpaces")]
    public IReadOnlyList<string>? ExcludeSpaces { get; init; }

    /// <summary>
    /// Maps attributes or field names of Confluence spaces to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Confluence fields. For more information, see Mapping data source fields. The Confluence data source field names must exist in your Confluence custom metadata. If you specify the SpaceFieldMappings parameter, you must specify at least one field mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpaceFieldMappings")]
    public IReadOnlyList<ConfluenceSpaceToIndexFieldMapping>? SpaceFieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfluenceSpaceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CrawlPersonalSpaces.ValueEquals(other.CrawlPersonalSpaces)
            && CrawlArchivedSpaces.ValueEquals(other.CrawlArchivedSpaces)
            && IncludeSpaces.ValueEquals(other.IncludeSpaces)
            && ExcludeSpaces.ValueEquals(other.ExcludeSpaces)
            && SpaceFieldMappings.ValueEquals(other.SpaceFieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CrawlPersonalSpaces);
        hash.AddValue(CrawlArchivedSpaces);
        hash.AddValue(IncludeSpaces);
        hash.AddValue(ExcludeSpaces);
        hash.AddValue(SpaceFieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
