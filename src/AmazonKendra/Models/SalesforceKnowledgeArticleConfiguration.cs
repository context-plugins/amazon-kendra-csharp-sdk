using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record SalesforceKnowledgeArticleConfiguration
{
    /// <summary>
    /// Specifies the document states that should be included when Amazon Kendra indexes knowledge articles. You must specify at least one state.
    /// </summary>
    [JsonPropertyName("IncludedStates")]
    public required IReadOnlyList<IncludedState> IncludedStates
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StandardKnowledgeArticleTypeConfiguration")]
    public SalesforceStandardKnowledgeArticleTypeConfiguration? StandardKnowledgeArticleTypeConfiguration { get; init; }

    /// <summary>
    /// Configuration information for custom Salesforce knowledge articles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomKnowledgeArticleTypeConfigurations")]
    public IReadOnlyList<SalesforceCustomKnowledgeArticleTypeConfiguration>? CustomKnowledgeArticleTypeConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SalesforceKnowledgeArticleConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncludedStates.ValueEquals(other.IncludedStates)
            && StandardKnowledgeArticleTypeConfiguration.ValueEquals(other.StandardKnowledgeArticleTypeConfiguration)
            && CustomKnowledgeArticleTypeConfigurations.ValueEquals(other.CustomKnowledgeArticleTypeConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncludedStates);
        hash.AddValue(StandardKnowledgeArticleTypeConfiguration);
        hash.AddValue(CustomKnowledgeArticleTypeConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
