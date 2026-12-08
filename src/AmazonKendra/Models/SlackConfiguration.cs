using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record SlackConfiguration
{
    /// <summary>
    /// The identifier of the team in the Slack workspace. For example, T0123456789. You can find your team ID in the URL of the main page of your Slack workspace. When you log in to Slack via a browser, you are directed to the URL of the main page. For example, https://app.slack.com/client/T0123456789/....
    /// </summary>
    [JsonPropertyName("TeamId")]
    public required string TeamId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret that contains the key-value pairs required to connect to your Slack workspace team. The secret must contain a JSON structure with the following keys: slackToken—The user or bot token created in Slack. For more information on creating a token in Slack, see Authentication for a Slack data source.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcConfiguration")]
    public DataSourceVpcConfiguration? VpcConfiguration { get; init; }

    /// <summary>
    /// Specify whether to index public channels, private channels, group messages, and direct messages. You can specify one or more of these options.
    /// </summary>
    [JsonPropertyName("SlackEntityList")]
    public required IReadOnlyList<SlackEntityList> SlackEntityList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// TRUE to use the Slack change log to determine which documents require updating in the index. Depending on the Slack change log's size, it may take longer for Amazon Kendra to use the change log than to scan all of your documents in Slack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UseChangeLog")]
    public bool? UseChangeLog { get; init; }

    /// <summary>
    /// TRUE to index bot messages from your Slack workspace team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CrawlBotMessage")]
    public bool? CrawlBotMessage { get; init; }

    /// <summary>
    /// TRUE to exclude archived messages to index from your Slack workspace team.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeArchived")]
    public bool? ExcludeArchived { get; init; }

    /// <summary>
    /// The date to start crawling your data from your Slack workspace team. The date must follow this format: yyyy-mm-dd.
    /// </summary>
    [JsonPropertyName("SinceCrawlDate")]
    public required string SinceCrawlDate
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of hours for change log to look back from when you last synchronized your data. You can look back up to 7 days or 168 hours. Change log updates your index only if new content was added since you last synced your data. Updated or deleted content from before you last synced does not get updated in your index. To capture updated or deleted content before you last synced, set the LookBackPeriod to the number of hours you want change log to look back.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LookBackPeriod")]
    public int? LookBackPeriod { get; init; }

    /// <summary>
    /// The list of private channel names from your Slack workspace team. You use this if you want to index specific private channels, not all private channels. You can also use regular expression patterns to filter private channels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateChannelFilter")]
    public IReadOnlyList<string>? PrivateChannelFilter { get; init; }

    /// <summary>
    /// The list of public channel names to index from your Slack workspace team. You use this if you want to index specific public channels, not all public channels. You can also use regular expression patterns to filter public channels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicChannelFilter")]
    public IReadOnlyList<string>? PublicChannelFilter { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain attached files in your Slack workspace team. Files that match the patterns are included in the index. Files that don't match the patterns are excluded from the index. If a file matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain attached files in your Slack workspace team. Files that match the patterns are excluded from the index. Files that don’t match the patterns are included in the index. If a file matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map Slack data source attributes or field names to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Slack fields. For more information, see Mapping data source fields. The Slack data source field names must exist in your Slack custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SlackConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TeamId.ValueEquals(other.TeamId)
            && SecretArn.ValueEquals(other.SecretArn)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && SlackEntityList.ValueEquals(other.SlackEntityList)
            && UseChangeLog.ValueEquals(other.UseChangeLog)
            && CrawlBotMessage.ValueEquals(other.CrawlBotMessage)
            && ExcludeArchived.ValueEquals(other.ExcludeArchived)
            && SinceCrawlDate.ValueEquals(other.SinceCrawlDate)
            && LookBackPeriod.ValueEquals(other.LookBackPeriod)
            && PrivateChannelFilter.ValueEquals(other.PrivateChannelFilter)
            && PublicChannelFilter.ValueEquals(other.PublicChannelFilter)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TeamId);
        hash.AddValue(SecretArn);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(SlackEntityList);
        hash.AddValue(UseChangeLog);
        hash.AddValue(CrawlBotMessage);
        hash.AddValue(ExcludeArchived);
        hash.AddValue(SinceCrawlDate);
        hash.AddValue(LookBackPeriod);
        hash.AddValue(PrivateChannelFilter);
        hash.AddValue(PublicChannelFilter);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(FieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
