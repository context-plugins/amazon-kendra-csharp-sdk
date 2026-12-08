using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record S3DataSourceConfiguration
{
    /// <summary>
    /// The name of the bucket that contains the documents.
    /// </summary>
    [JsonPropertyName("BucketName")]
    public required string BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of S3 prefixes for the documents that should be included in the index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPrefixes")]
    public IReadOnlyList<string>? InclusionPrefixes { get; init; }

    /// <summary>
    /// A list of glob patterns (patterns that can expand a wildcard pattern into a list of path names that match the given pattern) for certain file names and file types to include in your index. If a document matches both an inclusion and exclusion prefix or pattern, the exclusion prefix takes precendence and the document is not indexed. Examples of glob patterns include: /myapp/config/*—All files inside config directory. <b>/*.png—All .png files in all directories. </b>/*.{png, ico, md}—All .png, .ico or .md files in all directories. /myapp/src/**/*.ts—All .ts files inside src directory (and all its s
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InclusionPatterns")]
    public IReadOnlyList<string>? InclusionPatterns { get; init; }

    /// <summary>
    /// A list of glob patterns (patterns that can expand a wildcard pattern into a list of path names that match the given pattern) for certain file names and file types to exclude from your index. If a document matches both an inclusion and exclusion prefix or pattern, the exclusion prefix takes precendence and the document is not indexed. Examples of glob patterns include: /myapp/config/*—All files inside config directory. <b>/*.png—All .png files in all directories. </b>/*.{png, ico, md}—All .png, .ico or .md files in all directories. /myapp/src/**/*.ts—All .ts files inside src directory (and all its
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExclusionPatterns")]
    public IReadOnlyList<string>? ExclusionPatterns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DocumentsMetadataConfiguration")]
    public DocumentsMetadataConfiguration? DocumentsMetadataConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessControlListConfiguration")]
    public AccessControlListConfiguration? AccessControlListConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3DataSourceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BucketName.ValueEquals(other.BucketName)
            && InclusionPrefixes.ValueEquals(other.InclusionPrefixes)
            && InclusionPatterns.ValueEquals(other.InclusionPatterns)
            && ExclusionPatterns.ValueEquals(other.ExclusionPatterns)
            && DocumentsMetadataConfiguration.ValueEquals(other.DocumentsMetadataConfiguration)
            && AccessControlListConfiguration.ValueEquals(other.AccessControlListConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BucketName);
        hash.AddValue(InclusionPrefixes);
        hash.AddValue(InclusionPatterns);
        hash.AddValue(ExclusionPatterns);
        hash.AddValue(DocumentsMetadataConfiguration);
        hash.AddValue(AccessControlListConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
