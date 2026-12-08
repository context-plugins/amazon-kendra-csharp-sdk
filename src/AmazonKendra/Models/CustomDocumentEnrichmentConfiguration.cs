using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record CustomDocumentEnrichmentConfiguration
{
    /// <summary>
    /// Configuration information to alter document attributes or metadata fields and content when ingesting documents into Amazon Kendra.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InlineConfigurations")]
    public IReadOnlyList<InlineCustomDocumentEnrichmentConfiguration>? InlineConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreExtractionHookConfiguration")]
    public HookConfiguration? PreExtractionHookConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PostExtractionHookConfiguration")]
    public HookConfiguration? PostExtractionHookConfiguration { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role with permission to run PreExtractionHookConfiguration and PostExtractionHookConfiguration for altering document metadata and content during the document ingestion process. For more information, see an IAM roles for Amazon Kendra.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomDocumentEnrichmentConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InlineConfigurations.ValueEquals(other.InlineConfigurations)
            && PreExtractionHookConfiguration.ValueEquals(other.PreExtractionHookConfiguration)
            && PostExtractionHookConfiguration.ValueEquals(other.PostExtractionHookConfiguration)
            && RoleArn.ValueEquals(other.RoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InlineConfigurations);
        hash.AddValue(PreExtractionHookConfiguration);
        hash.AddValue(PostExtractionHookConfiguration);
        hash.AddValue(RoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
