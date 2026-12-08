using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record FsxConfiguration
{
    /// <summary>
    /// The identifier of the Amazon FSx file system. You can find your file system ID on the file system dashboard in the Amazon FSx console. For information on how to create a file system in Amazon FSx console, using Windows File Server as an example, see Amazon FSx Getting started guide.
    /// </summary>
    [JsonPropertyName("FileSystemId")]
    public required string FileSystemId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon FSx file system type. Windows is currently the only supported type.
    /// </summary>
    [JsonPropertyName("FileSystemType")]
    public string FileSystemType { get; } = "WINDOWS";

    [JsonPropertyName("VpcConfiguration")]
    public required DataSourceVpcConfiguration VpcConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Secrets Manager secret that contains the key-value pairs required to connect to your Amazon FSx file system. Windows is currently the only supported type. The secret must contain a JSON structure with the following keys: username—The Active Directory user name, along with the Domain Name System (DNS) domain name. For example, user@corp.example.com. The Active Directory user account must have read and mounting access to the Amazon FSx file system for Windows. password—The password of the Active Directory user account with read and mounting access to the Amaz
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretArn")]
    public string? SecretArn { get; init; }

    /// <summary>
    /// A list of regular expression patterns to include certain files in your Amazon FSx file system. Files that match the patterns are included in the index. Files that don't match the patterns are excluded from the index. If a file matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of regular expression patterns to exclude certain files in your Amazon FSx file system. Files that match the patterns are excluded from the index. Files that don't match the patterns are included in the index. If a file matches both an inclusion and exclusion pattern, the exclusion pattern takes precedence and the file isn't included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    /// <summary>
    /// A list of DataSourceToIndexFieldMapping objects that map Amazon FSx data source attributes or field names to Amazon Kendra index field names. To create custom fields, use the UpdateIndex API before you map to Amazon FSx fields. For more information, see Mapping data source fields. The Amazon FSx data source field names must exist in your Amazon FSx custom metadata.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldMappings")]
    public IReadOnlyList<DataSourceToIndexFieldMapping>? FieldMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FsxConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FileSystemId.ValueEquals(other.FileSystemId)
            && FileSystemType.ValueEquals(other.FileSystemType)
            && VpcConfiguration.ValueEquals(other.VpcConfiguration)
            && SecretArn.ValueEquals(other.SecretArn)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && FieldMappings.ValueEquals(other.FieldMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FileSystemId);
        hash.AddValue(FileSystemType);
        hash.AddValue(VpcConfiguration);
        hash.AddValue(SecretArn);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(FieldMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
