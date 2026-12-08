using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record SiteMapsConfiguration
{
    /// <summary>
    /// The list of sitemap URLs of the websites you want to crawl. The list can include a maximum of three sitemap URLs.
    /// </summary>
    [JsonPropertyName("SiteMaps")]
    public required IReadOnlyList<string> SiteMaps
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SiteMapsConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SiteMaps.ValueEquals(other.SiteMaps)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SiteMaps);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
