using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record OneDriveConfiguration
{
    /// <summary>
    /// The Azure Active Directory domain of the organization.
    /// </summary>
    [JsonPropertyName("TenantDomain")]
    public required string TenantDomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Managersecret that contains the user name and password to connect to OneDrive. The user name should be the application ID for the OneDrive application, and the password is the application key for the OneDrive application.
    /// </summary>
    [JsonPropertyName("SecretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("OneDriveUsers")]
    public required OneDriveUsers OneDriveUsers
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of regular expression patterns to include certain documents in your OneDrive. Documents that match the patterns are included in the index. Documents that don't match the patterns are excluded from the index. If a document matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the document isn't included in the index. The pattern is applied to the file name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain documents in your OneDrive. Documents that match the patterns are excluded from the index. Documents that don't match the patterns are included in the index. If a document matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the document isn't included in the index. The pattern is applied to the file name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map OneDrive data source attributes or field names to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to OneDrive fields. For more information, see Mapping data source fields. The OneDrive data source field names must exist in your OneDrive custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    /// <summary>
    /// TRUE to disable local groups information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableLocalGroups")]
    public bool? DisableLocalGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OneDriveConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TenantDomain.ValueEquals(other.TenantDomain)
            && SecretArn.ValueEquals(other.SecretArn)
            && OneDriveUsers.ValueEquals(other.OneDriveUsers)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && DisableLocalGroups.ValueEquals(other.DisableLocalGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TenantDomain);
        hash.AddValue(SecretArn);
        hash.AddValue(OneDriveUsers);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(FieldMappings);
        hash.AddValue(DisableLocalGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
