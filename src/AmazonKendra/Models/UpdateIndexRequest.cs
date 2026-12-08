using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record UpdateIndexRequest
{
    /// <summary>
    /// The identifier of the index you want to update.
    /// </summary>
    [JsonPropertyName("Id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A new name for the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// An Identity and Access Management (IAM) role that gives Amazon Kendra permission to access Amazon CloudWatch logs and metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// A new description for the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The document metadata configuration you want to update for the index. Document metadata are fields or attributes associated with your documents. For example, the company department name associated with each document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentMetadataConfigurationUpdates")]
    public IReadOnlyList<DocumentMetadataConfiguration>? DocumentMetadataConfigurationUpdates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityUnits")]
    public CapacityUnitsConfiguration? CapacityUnits { get; init; }

    /// <summary>
    /// The user token configuration. If you're using an Amazon Kendra Gen AI Enterprise Edition index and you try to use UserTokenConfigurations to configure user context policy, Amazon Kendra returns a ValidationException error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserTokenConfigurations")]
    public IReadOnlyList<UserTokenConfiguration>? UserTokenConfigurations { get; init; }

    /// <summary>
    /// The user context policy. If you're using an Amazon Kendra Gen AI Enterprise Edition index, you can only use ATTRIBUTE_FILTER to filter search results by user context. If you're using an Amazon Kendra Gen AI Enterprise Edition index and you try to use USER_TOKEN to configure user context policy, Amazon Kendra returns a ValidationException error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserContextPolicy")]
    public UserContextPolicyUpdateIndexRequest? UserContextPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupResolutionConfiguration")]
    public UserGroupResolutionConfiguration? UserGroupResolutionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateIndexRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && RoleArn.ValueEquals(other.RoleArn)
            && Description.ValueEquals(other.Description)
            && DocumentMetadataConfigurationUpdates.ValueEquals(other.DocumentMetadataConfigurationUpdates)
            && CapacityUnits.ValueEquals(other.CapacityUnits)
            && UserTokenConfigurations.ValueEquals(other.UserTokenConfigurations)
            && UserContextPolicy.ValueEquals(other.UserContextPolicy)
            && UserGroupResolutionConfiguration.ValueEquals(other.UserGroupResolutionConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(RoleArn);
        hash.AddValue(Description);
        hash.AddValue(DocumentMetadataConfigurationUpdates);
        hash.AddValue(CapacityUnits);
        hash.AddValue(UserTokenConfigurations);
        hash.AddValue(UserContextPolicy);
        hash.AddValue(UserGroupResolutionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
