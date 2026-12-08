using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record ContentSourceConfiguration
{
    /// <summary>
    /// The identifier of the data sources you want to use for your Amazon Kendra experience.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataSourceIds")]
    public IReadOnlyList<string>? DataSourceIds { get; init; }

    /// <summary>
    /// The identifier of the FAQs that you want to use for your Amazon Kendra experience.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FaqIds")]
    public IReadOnlyList<string>? FaqIds { get; init; }

    /// <summary>
    /// TRUE to use documents you indexed directly using the BatchPutDocument API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DirectPutContent")]
    public bool? DirectPutContent { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContentSourceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataSourceIds.ValueEquals(other.DataSourceIds)
            && FaqIds.ValueEquals(other.FaqIds)
            && DirectPutContent.ValueEquals(other.DirectPutContent)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataSourceIds);
        hash.AddValue(FaqIds);
        hash.AddValue(DirectPutContent);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
