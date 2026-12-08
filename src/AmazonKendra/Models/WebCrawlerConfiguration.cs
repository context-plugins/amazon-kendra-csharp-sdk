using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record WebCrawlerConfiguration
{
    [JsonPropertyName("Urls")]
    public required Urls Urls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The 'depth' or number of levels from the seed level to crawl. For example, the seed URL page is depth 1 and any hyperlinks on this page that are also crawled are depth 2.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlDepth")]
    public int? CrawlDepth { get; init; }

    /// <summary>
    /// The maximum number of URLs on a web page to include when crawling a website. This number is per web page. As a website’s web pages are crawled, any URLs the web pages link to are also crawled. URLs on a web page are crawled in order of appearance. The default maximum links per page is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxLinksPerPage")]
    public int? MaxLinksPerPage { get; init; }

    /// <summary>
    /// The maximum size (in MB) of a web page or attachment to crawl. Files larger than this size (in MB) are skipped/not crawled. The default maximum size of a web page or attachment is set to 50 MB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxContentSizePerPageInMegaBytes")]
    public double? MaxContentSizePerPageInMegaBytes { get; init; }

    /// <summary>
    /// The maximum number of URLs crawled per website host per minute. A minimum of one URL is required. The default maximum number of URLs crawled per website host per minute is 300.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxUrlsPerMinuteCrawlRate")]
    public int? MaxUrlsPerMinuteCrawlRate { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain URLs to crawl. URLs that match the patterns are included in the index. URLs that don't match the patterns are excluded from the index. If a URL matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the URL file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UrlInclusionPatterns")]
    public IReadOnlyList<string>? UrlInclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain URLs to crawl. URLs that match the patterns are excluded from the index. URLs that don't match the patterns are included in the index. If a URL matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the URL file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UrlExclusionPatterns")]
    public IReadOnlyList<string>? UrlExclusionPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProxyConfiguration")]
    public ProxyConfiguration? ProxyConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationConfiguration")]
    public AuthenticationConfiguration? AuthenticationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebCrawlerConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Urls.ValueEquals(other.Urls)
            && CrawlDepth.ValueEquals(other.CrawlDepth)
            && MaxLinksPerPage.ValueEquals(other.MaxLinksPerPage)
            && MaxContentSizePerPageInMegaBytes.ValueEquals(other.MaxContentSizePerPageInMegaBytes)
            && MaxUrlsPerMinuteCrawlRate.ValueEquals(other.MaxUrlsPerMinuteCrawlRate)
            && UrlInclusionPatterns.ValueEquals(other.UrlInclusionPatterns)
            && UrlExclusionPatterns.ValueEquals(other.UrlExclusionPatterns)
            && ProxyConfiguration.ValueEquals(other.ProxyConfiguration)
            && AuthenticationConfiguration.ValueEquals(other.AuthenticationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Urls);
        hash.AddValue(CrawlDepth);
        hash.AddValue(MaxLinksPerPage);
        hash.AddValue(MaxContentSizePerPageInMegaBytes);
        hash.AddValue(MaxUrlsPerMinuteCrawlRate);
        hash.AddValue(UrlInclusionPatterns);
        hash.AddValue(UrlExclusionPatterns);
        hash.AddValue(ProxyConfiguration);
        hash.AddValue(AuthenticationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
