using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;
using AmazonKendra.Models.Enums;

namespace AmazonKendra.Models;

public record DescribeIndexResponse
{
    /// <summary>
    /// The name of the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The identifier of the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Kendra edition used for the index. You decide the edition when you create the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Edition")]
    public EditionDescribeIndexResponse? Edition { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role that gives Amazon Kendra permission to write to your Amazon CloudWatch logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerSideEncryptionConfiguration")]
    public ServerSideEncryptionConfiguration? ServerSideEncryptionConfiguration { get; init; }

    /// <summary>
    /// The current status of the index. When the value is ACTIVE, the index is ready for use. If the Status field value is FAILED, the ErrorMessage field contains a message that explains why.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsKendraFrontendServiceIndexesApi? Status { get; init; }

    /// <summary>
    /// The description for the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Unix timestamp when the index was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The Unix timestamp when the index was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// Configuration information for document metadata or fields. Document metadata are fields or attributes associated with your documents. For example, the company department name associated with each document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentMetadataConfigurations")]
    public IReadOnlyList<DocumentMetadataConfiguration>? DocumentMetadataConfigurations { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IndexStatistics")]
    public IndexStatistics? IndexStatistics { get; init; }

    /// <summary>
    /// When the Status field value is FAILED, the ErrorMessage field contains a message that explains why.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityUnits")]
    public CapacityUnitsConfiguration? CapacityUnits { get; init; }

    /// <summary>
    /// The user token configuration for the Amazon Kendra index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserTokenConfigurations")]
    public IReadOnlyList<UserTokenConfiguration>? UserTokenConfigurations { get; init; }

    /// <summary>
    /// The user context policy for the Amazon Kendra index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserContextPolicy")]
    public UserContextPolicyDescribeIndexResponse? UserContextPolicy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupResolutionConfiguration")]
    public UserGroupResolutionConfiguration? UserGroupResolutionConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeIndexResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Id.ValueEquals(other.Id)
            && Edition.ValueEquals(other.Edition)
            && RoleArn.ValueEquals(other.RoleArn)
            && ServerSideEncryptionConfiguration.ValueEquals(other.ServerSideEncryptionConfiguration)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && DocumentMetadataConfigurations.ValueEquals(other.DocumentMetadataConfigurations)
            && IndexStatistics.ValueEquals(other.IndexStatistics)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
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
        hash.AddValue(Name);
        hash.AddValue(Id);
        hash.AddValue(Edition);
        hash.AddValue(RoleArn);
        hash.AddValue(ServerSideEncryptionConfiguration);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(DocumentMetadataConfigurations);
        hash.AddValue(IndexStatistics);
        hash.AddValue(ErrorMessage);
        hash.AddValue(CapacityUnits);
        hash.AddValue(UserTokenConfigurations);
        hash.AddValue(UserContextPolicy);
        hash.AddValue(UserGroupResolutionConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
