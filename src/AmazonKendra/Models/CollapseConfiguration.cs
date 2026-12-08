using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record CollapseConfiguration
{
    /// <summary>
    /// The document attribute used to group search results. You can use any attribute that has the Sortable flag set to true. You can also sort by any of the following built-in attributes:"_category","_created_at", "_last_updated_at", "_version", "_view_count".
    /// </summary>
    [JsonPropertyName("DocumentAttributeKey")]
    public required string DocumentAttributeKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A prioritized list of document attributes/fields that determine the primary document among those in a collapsed group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortingConfigurations")]
    public IReadOnlyList<SortingConfiguration>? SortingConfigurations { get; init; }

    /// <summary>
    /// Specifies the behavior for documents without a value for the collapse attribute. Amazon Kendra offers three customization options: Choose to COLLAPSE all documents with null or missing values in one group. This is the default configuration. Choose to IGNORE documents with null or missing values. Ignored documents will not appear in query results. Choose to EXPAND each document with a null or missing value into a group of its own.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MissingAttributeKeyStrategy")]
    public MissingAttributeKeyStrategy? MissingAttributeKeyStrategy { get; init; }

    /// <summary>
    /// Specifies whether to expand the collapsed results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Expand")]
    public bool? Expand { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpandConfiguration")]
    public ExpandConfiguration? ExpandConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CollapseConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DocumentAttributeKey.ValueEquals(other.DocumentAttributeKey)
            && SortingConfigurations.ValueEquals(other.SortingConfigurations)
            && MissingAttributeKeyStrategy.ValueEquals(other.MissingAttributeKeyStrategy)
            && Expand.ValueEquals(other.Expand)
            && ExpandConfiguration.ValueEquals(other.ExpandConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DocumentAttributeKey);
        hash.AddValue(SortingConfigurations);
        hash.AddValue(MissingAttributeKeyStrategy);
        hash.AddValue(Expand);
        hash.AddValue(ExpandConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
