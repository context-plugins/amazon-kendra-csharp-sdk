using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record GroupMembers
{
    /// <summary>
    /// A list of users that belong to a group. This can also include sub groups. For example, the sub groups "Research", "Engineering", and "Sales and Marketing" all belong to the group "Company A".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberGroups")]
    public IReadOnlyList<MemberGroup>? MemberGroups { get; init; }

    /// <summary>
    /// A list of users that belong to a group. For example, a list of interns all belong to the "Interns" group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemberUsers")]
    public IReadOnlyList<MemberUser>? MemberUsers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3PathforGroupMembers")]
    public S3Path? S3PathforGroupMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GroupMembers? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MemberGroups.ValueEquals(other.MemberGroups)
            && MemberUsers.ValueEquals(other.MemberUsers)
            && S3PathforGroupMembers.ValueEquals(other.S3PathforGroupMembers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MemberGroups);
        hash.AddValue(MemberUsers);
        hash.AddValue(S3PathforGroupMembers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
