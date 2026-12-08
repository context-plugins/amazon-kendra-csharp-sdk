using System;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Enum;

namespace AmazonKendra.Models.Enums;

/// <summary>
/// You can choose one of the following modes: HOST_ONLY—crawl only the website host names. For example, if the seed URL is "abc.example.com", then only URLs with host name "abc.example.com" are crawled. SUBDOMAINS—crawl the website host names with subdomains. For example, if the seed URL is "abc.example.com", then "a.abc.example.com" and "b.abc.example.com" are also crawled. EVERYTHING—crawl the website host names with subdomains and other domains that the web pages link to. The default mode is set to HOST_ONLY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WebCrawlerMode>))]
public sealed class WebCrawlerMode : OpenStringEnum<WebCrawlerMode>
{
    private WebCrawlerMode(string value) : base(value)
    {
    }

    public static readonly WebCrawlerMode HostOnly = new("HOST_ONLY");

    public static readonly WebCrawlerMode Subdomains = new("SUBDOMAINS");

    public static readonly WebCrawlerMode Everything = new("EVERYTHING");

    public TResult Match<TResult>(Func<TResult> onHostOnly,
        Func<TResult> onSubdomains,
        Func<TResult> onEverything,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == HostOnly => onHostOnly(),
            _ when this == Subdomains => onSubdomains(),
            _ when this == Everything => onEverything(),
            _ => otherwise(Value)
        };

    public void Match(Action onHostOnly, Action onSubdomains, Action onEverything, Action<string> otherwise)
    {
        if (this == HostOnly) onHostOnly();
        else if (this == Subdomains) onSubdomains();
        else if (this == Everything) onEverything();
        else otherwise(Value);
    }
}
