using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record OneDriveUsers
{
    /// <summary>
    /// A list of users whose documents should be indexed. Specify the user names in email format, for example, username@tenantdomain. If you need to index the documents of more than 10 users, use the OneDriveUserS3Path field to specify the location of a file containing a list of users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OneDriveUserList")]
    public IReadOnlyList<string>? OneDriveUserList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OneDriveUserS3Path")]
    public S3Path? OneDriveUserS3Path { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OneDriveUsers? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OneDriveUserList.ValueEquals(other.OneDriveUserList)
            && OneDriveUserS3Path.ValueEquals(other.OneDriveUserS3Path)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OneDriveUserList);
        hash.AddValue(OneDriveUserS3Path);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
