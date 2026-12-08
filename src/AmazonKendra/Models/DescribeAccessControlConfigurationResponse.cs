using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonKendra.Core.Extensions;
using AmazonKendra.Core.Models;

namespace AmazonKendra.Models;

public record DescribeAccessControlConfigurationResponse
{
    /// <summary>
    /// The name for the access control configuration.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for the access control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The error message containing details if there are issues processing the access control configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Information on principals (users and/or groups) and which documents they should have access to. This is useful for user context filtering, where search results are filtered based on the user or their group access to documents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessControlList")]
    public IReadOnlyList<Principal>? AccessControlList { get; init; }

    /// <summary>
    /// The list of principal lists that define the hierarchy for which documents users should have access to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchicalAccessControlList")]
    public IReadOnlyList<HierarchicalPrincipal>? HierarchicalAccessControlList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAccessControlConfigurationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && ErrorMessage.ValueEquals(other.ErrorMessage)
            && AccessControlList.ValueEquals(other.AccessControlList)
            && HierarchicalAccessControlList.ValueEquals(other.HierarchicalAccessControlList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(ErrorMessage);
        hash.AddValue(AccessControlList);
        hash.AddValue(HierarchicalAccessControlList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
