using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record SeedUrlConfiguration
{
    /// <summary>
    /// The list of seed or starting point URLs of the websites you want to crawl. The list can include a maximum of 100 seed URLs.
    /// </summary>
    [JsonPropertyName("SeedUrls")]
    public required IReadOnlyList<string> SeedUrls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// You can choose one of the following modes: HOST_ONLY—crawl only the website host names. For example, if the seed URL is "abc.example.com", then only URLs with host name "abc.example.com" are crawled. SUBDOMAINS—crawl the website host names with subdomains. For example, if the seed URL is "abc.example.com", then "a.abc.example.com" and "b.abc.example.com" are also crawled. EVERYTHING—crawl the website host names with subdomains and other domains that the web pages link to. The default mode is set to HOST_ONLY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WebCrawlerMode")]
    public WebCrawlerMode? WebCrawlerMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SeedUrlConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SeedUrls.ValueEquals(other.SeedUrls)
            && WebCrawlerMode.ValueEquals(other.WebCrawlerMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SeedUrls);
        hash.AddValue(WebCrawlerMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
