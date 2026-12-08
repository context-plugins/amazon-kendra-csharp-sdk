using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record CreateThesaurusRequest
{
    /// <summary>
    /// The identifier of the index for the thesaurus.
    /// </summary>
    [JsonPropertyName("IndexId")]
    public required string IndexId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A name for the thesaurus.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description for the thesaurus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role with permission to access your S3 bucket that contains the thesaurus file. For more information, see IAM access roles for Amazon Kendra.
    /// </summary>
    [JsonPropertyName("RoleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key-value pairs that identify or categorize the thesaurus. You can also use tags to help control access to the thesaurus. Tag keys and values can consist of Unicode letters, digits, white space, and any of the following symbols: _ . : / = + - @.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonPropertyName("SourceS3Path")]
    public required S3Path SourceS3Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A token that you provide to identify the request to create a thesaurus. Multiple calls to the CreateThesaurus API with the same client token will create only one thesaurus.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateThesaurusRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IndexId.ValueEquals(other.IndexId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && RoleArn.ValueEquals(other.RoleArn)
            && Tags.ValueEquals(other.Tags)
            && SourceS3Path.ValueEquals(other.SourceS3Path)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IndexId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(RoleArn);
        hash.AddValue(Tags);
        hash.AddValue(SourceS3Path);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
